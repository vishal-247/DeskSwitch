using System;
using System.Runtime.InteropServices;

namespace DeskSwitch
{
    internal static class DesktopSwitcher
    {
        public static void SwitchLeft()
        {
            SendDesktopHotkey(NativeMethods.VK_LEFT);
        }

        public static void SwitchRight()
        {
            SendDesktopHotkey(NativeMethods.VK_RIGHT);
        }

        public static void OpenTaskView()
        {
            SendWinHotkey(NativeMethods.VK_TAB);
        }

        public static void ShowDesktop()
        {
            SendWinHotkey(NativeMethods.VK_D);
        }

        public static void ReplayMiddleClick()
        {
            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[2];

            inputs[0] = CreateMouseInput(NativeMethods.MOUSEEVENTF_MIDDLEDOWN);
            inputs[1] = CreateMouseInput(NativeMethods.MOUSEEVENTF_MIDDLEUP);

            int size = Marshal.SizeOf(typeof(NativeMethods.INPUT));
            NativeMethods.SendInput((uint)inputs.Length, inputs, size);
        }

        private static void SendWinHotkey(ushort vk)
        {
            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[4];

            inputs[0] = CreateKeyInput(NativeMethods.VK_LWIN, 0);
            inputs[1] = CreateKeyInput(vk, 0);
            inputs[2] = CreateKeyInput(vk, NativeMethods.KEYEVENTF_KEYUP);
            inputs[3] = CreateKeyInput(NativeMethods.VK_LWIN, NativeMethods.KEYEVENTF_KEYUP);

            int size = Marshal.SizeOf(typeof(NativeMethods.INPUT));
            NativeMethods.SendInput((uint)inputs.Length, inputs, size);
        }

        private static void SendDesktopHotkey(ushort arrowVk)
        {
            NativeMethods.INPUT[] inputs = new NativeMethods.INPUT[6];

            inputs[0] = CreateKeyInput(NativeMethods.VK_LCONTROL, 0);
            inputs[1] = CreateKeyInput(NativeMethods.VK_LWIN, 0);
            inputs[2] = CreateKeyInput(arrowVk, NativeMethods.KEYEVENTF_EXTENDEDKEY);
            inputs[3] = CreateKeyInput(arrowVk, NativeMethods.KEYEVENTF_EXTENDEDKEY | NativeMethods.KEYEVENTF_KEYUP);
            inputs[4] = CreateKeyInput(NativeMethods.VK_LWIN, NativeMethods.KEYEVENTF_KEYUP);
            inputs[5] = CreateKeyInput(NativeMethods.VK_LCONTROL, NativeMethods.KEYEVENTF_KEYUP);

            int size = Marshal.SizeOf(typeof(NativeMethods.INPUT));
            NativeMethods.SendInput((uint)inputs.Length, inputs, size);
        }

        private static NativeMethods.INPUT CreateKeyInput(ushort vk, uint flags)
        {
            NativeMethods.INPUT input = new NativeMethods.INPUT();
            input.type = NativeMethods.INPUT_KEYBOARD;
            input.U.ki.wVk = vk;
            input.U.ki.wScan = 0;
            input.U.ki.dwFlags = flags;
            input.U.ki.time = 0;
            input.U.ki.dwExtraInfo = NativeMethods.SYNTHETIC_EXTRA_INFO;
            return input;
        }

        private static NativeMethods.INPUT CreateMouseInput(uint flags)
        {
            NativeMethods.INPUT input = new NativeMethods.INPUT();
            input.type = NativeMethods.INPUT_MOUSE;
            input.U.mi.dx = 0;
            input.U.mi.dy = 0;
            input.U.mi.mouseData = 0;
            input.U.mi.dwFlags = flags;
            input.U.mi.time = 0;
            input.U.mi.dwExtraInfo = NativeMethods.SYNTHETIC_EXTRA_INFO;
            return input;
        }
    }
}
