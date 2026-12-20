using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace DeskSwitch
{
    internal sealed class MouseHook : IDisposable
    {
        private const int CooldownMs = 120;

        private readonly SynchronizationContext _uiContext;
        private readonly NativeMethods.LowLevelMouseProc _proc;
        private IntPtr _hookHandle = IntPtr.Zero;

        private volatile bool _enabled = true;
        private volatile int _thresholdPx = AppSettings.DefaultThresholdPx;
        private volatile bool _naturalDirection = true;
        private volatile bool _verticalGesturesEnabled = true;

        private bool _middleDown;
        private int _startX;
        private int _startY;
        private bool _gestureTriggered;
        private bool _verticalCancelled;
        private int _lastSwitchTick;
        private bool _disposed;

        public MouseHook(SynchronizationContext uiContext)
        {
            _uiContext = uiContext;
            _proc = HookCallback;
        }

        public void ApplySettings(AppSettings settings)
        {
            if (settings == null)
                return;

            bool wasEnabled = _enabled;
            _thresholdPx = settings.DragThresholdPx;
            _naturalDirection = settings.NaturalDirection;
            _verticalGesturesEnabled = settings.EnableVerticalGestures;
            _enabled = settings.Enabled;

            if (wasEnabled && !_enabled)
                ResetState();
        }

        public void Install()
        {
            if (_hookHandle != IntPtr.Zero)
                return;

            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                IntPtr moduleHandle = NativeMethods.GetModuleHandle(curModule.ModuleName);
                _hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _proc, moduleHandle, 0);
            }

            if (_hookHandle == IntPtr.Zero)
            {
                int err = Marshal.GetLastWin32Error();
                throw new Win32Exception(err, "Failed to install low-level mouse hook.");
            }
        }

        public void Uninstall()
        {
            ResetState();
            if (_hookHandle != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookHandle);
                _hookHandle = IntPtr.Zero;
            }
        }

        private void ResetState()
        {
            _middleDown = false;
            _gestureTriggered = false;
            _verticalCancelled = false;
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            try
            {
                if (nCode >= 0 && _enabled)
                {
                    int msg = wParam.ToInt32();
                    if (msg == NativeMethods.WM_MBUTTONDOWN ||
                        msg == NativeMethods.WM_MBUTTONUP ||
                        msg == NativeMethods.WM_MOUSEMOVE)
                    {
                        NativeMethods.MSLLHOOKSTRUCT info =
                            (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(
                                lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));

                        // Never re-intercept synthetic events emitted by DeskSwitch itself.
                        if (info.dwExtraInfo == NativeMethods.SYNTHETIC_EXTRA_INFO)
                            return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);

                        if (msg == NativeMethods.WM_MBUTTONDOWN)
                        {
                            _middleDown = true;
                            _startX = info.pt.x;
                            _startY = info.pt.y;
                            _gestureTriggered = false;
                            _verticalCancelled = false;
                            return (IntPtr)1;
                        }

                        if (msg == NativeMethods.WM_MOUSEMOVE && _middleDown)
                        {
                            if (!_gestureTriggered && !_verticalCancelled)
                            {
                                int dx = info.pt.x - _startX;
                                int dy = info.pt.y - _startY;
                                int absDx = Math.Abs(dx);
                                int absDy = Math.Abs(dy);
                                int threshold = _thresholdPx;

                                if (absDx >= threshold && absDx >= absDy)
                                {
                                    _gestureTriggered = true;
                                    int now = Environment.TickCount;
                                    if (unchecked(now - _lastSwitchTick) >= CooldownMs)
                                    {
                                        _lastSwitchTick = now;
                                        bool draggedLeft = dx < 0;
                                        bool goRight = _naturalDirection ? draggedLeft : !draggedLeft;
                                        DispatchDesktopSwitch(goRight);
                                    }
                                }
                                else if (absDy >= threshold && absDy > absDx)
                                {
                                    if (_verticalGesturesEnabled)
                                    {
                                        _gestureTriggered = true;
                                        int now = Environment.TickCount;
                                        if (unchecked(now - _lastSwitchTick) >= CooldownMs)
                                        {
                                            _lastSwitchTick = now;
                                            bool draggedUp = dy < 0;
                                            DispatchVerticalGesture(draggedUp);
                                        }
                                    }
                                    else
                                    {
                                        _verticalCancelled = true;
                                    }
                                }
                            }
                        }
                        else if (msg == NativeMethods.WM_MBUTTONUP && _middleDown)
                        {
                            bool shouldReplayClick = !_gestureTriggered && !_verticalCancelled;
                            ResetState();

                            if (shouldReplayClick)
                                DispatchReplayMiddleClick();

                            return (IntPtr)1;
                        }
                    }
                }
            }
            catch
            {
                ResetState();
            }

            return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        private void DispatchDesktopSwitch(bool goRight)
        {
            SendOrPostCallback callback = delegate(object state)
            {
                if ((bool)state)
                    DesktopSwitcher.SwitchRight();
                else
                    DesktopSwitcher.SwitchLeft();
            };

            if (_uiContext != null)
                _uiContext.Post(callback, goRight);
            else
                callback(goRight);
        }

        private void DispatchVerticalGesture(bool draggedUp)
        {
            SendOrPostCallback callback = delegate(object state)
            {
                if ((bool)state)
                    DesktopSwitcher.OpenTaskView();
                else
                    DesktopSwitcher.ShowDesktop();
            };

            if (_uiContext != null)
                _uiContext.Post(callback, draggedUp);
            else
                callback(draggedUp);
        }

        private void DispatchReplayMiddleClick()
        {
            SendOrPostCallback callback = delegate(object state)
            {
                DesktopSwitcher.ReplayMiddleClick();
            };

            if (_uiContext != null)
                _uiContext.Post(callback, null);
            else
                callback(null);
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;
            Uninstall();
        }
    }
}
