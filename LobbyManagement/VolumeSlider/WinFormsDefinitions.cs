using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace LobbyManagement.VolumeSlider;

static class WinFormsDefinitions
{
    public const int WM_LBUTTONDOWN = 0x0201;
    public const int WM_LBUTTONUP = 0x0202;
    public const int WM_LBUTTONDBLCLK = 0x0203;
    public const int WM_NCACTIVATE = 0x0086;
    public const int WM_REFLECT_NOTIFY = 0x2000 + 0x004E;

    public const int TBM_GETTHUMBRECT = 0x0419;

    public const nint MK_LBUTTON = 0x0001;

    public const int WS_EX_NOACTIVATE = 0x08000000;
    public const int WS_EX_TOOLWINDOW = 0x00000080;

    public const int NM_CUSTOMDRAW = -12;

    public const int CDDS_PREPAINT = 1;
    public const int CDDS_ITEMPREPAINT = 0x10001;

    public const int TBCD_THUMB = 2;

    public const nint CDRF_NOTIFYITEMDRAW = 0x20;
    public const nint CDRF_SKIPDEFAULT = 4;


    //https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-nmhdr
    [StructLayout(LayoutKind.Sequential)]
    public struct NMHDR
    {
        public IntPtr hwndFrom;
        public UIntPtr idFrom;
        public int code;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int left, top, right, bottom;
    }

    //https://learn.microsoft.com/en-us/windows/win32/api/commctrl/ns-commctrl-nmcustomdraw
    [StructLayout(LayoutKind.Sequential)]
    public struct NMCUSTOMDRAW
    {
        public NMHDR hdr;
        public int dwDrawStage;
        public IntPtr hdc;
        public RECT rc;
        public UIntPtr dwItemSpec;
        public int uItemState;
        public IntPtr lItemlParam;
    }

    public static IntPtr MakeLParam(Point p)
    {
        return (IntPtr)((p.Y << 16) | (p.X & 0xFFFF));
    }
}
