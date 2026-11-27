using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace LobbyManagement.VolumeSlider;

using static WinFormsDefinitions;

class PopupTrackBar : TrackBar
{
    bool _injecting;

    public PopupTrackBar()
    {
        SetStyle(ControlStyles.Selectable, false);
    }

    protected override unsafe void WndProc(ref Message m)
    {
        if (m.Msg == WM_REFLECT_NOTIFY && VisualStyleRenderer.IsSupported)
        {
            var nm = *(NMCUSTOMDRAW*)m.LParam;
            if (nm.hdr.code is NM_CUSTOMDRAW)
            {
                if (nm.dwDrawStage is CDDS_PREPAINT)
                {
                    m.Result = CDRF_NOTIFYITEMDRAW;
                    return;
                }
                if (nm.dwDrawStage == CDDS_ITEMPREPAINT && (int)nm.dwItemSpec == TBCD_THUMB)
                {
                    using (var g = Graphics.FromHdc(nm.hdc))
                    {
                        var r = new VisualStyleRenderer(VisualStyleElement.TrackBar.ThumbRight.Focused);
                        r.DrawBackground(g, Rectangle.FromLTRB(nm.rc.left, nm.rc.top, nm.rc.right, nm.rc.bottom));
                    }
                    m.Result = CDRF_SKIPDEFAULT;
                    return;
                }
                m.Result = IntPtr.Zero;
                return;
            }
        }

        if (!_injecting && m.Msg is WM_LBUTTONDOWN or WM_LBUTTONUP or WM_LBUTTONDBLCLK)
        {
            return;
        }
        base.WndProc(ref m);
    }

    public unsafe Rectangle GetThumbRect()
    {
        RECT rect = default; //RECT
        var m = Message.Create(Handle, TBM_GETTHUMBRECT, IntPtr.Zero, (IntPtr)(&rect));
        WndProc(ref m);
        return Rectangle.FromLTRB(rect.left, rect.top, rect.right, rect.bottom);
    }

    public Point GetThumbCenter()
    {
        Rectangle r = GetThumbRect();
        return new Point(r.Left + r.Width / 2, r.Top + r.Height / 2);
    }

    public void BeginDrag() => InjectLeft(down: true, GetThumbCenter());

    public void EndDrag() => InjectLeft(down: false, PointToClient(Cursor.Position));

    public void InjectLeft(bool down, Point clientPosition)
    {
        _injecting = true;
        try
        {
            var m = Message.Create(
                Handle,
                down ? WM_LBUTTONDOWN : WM_LBUTTONUP,
                down ? MK_LBUTTON : IntPtr.Zero,
                MakeLParam(clientPosition));
            WndProc(ref m);
        }
        finally
        {
            _injecting = false;
        }
    }
}
