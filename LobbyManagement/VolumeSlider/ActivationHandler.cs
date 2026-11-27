using System;
using System.Windows.Forms;

namespace LobbyManagement.VolumeSlider;

using static WinFormsDefinitions;

class ActivationHandler : NativeWindow, IDisposable
{
    public bool SuppressDeactivation { get; set; }

    public ActivationHandler(Form form)
    {
        AssignHandle(form.Handle);
    }

    protected override void WndProc(ref Message m)
    {
        const nint WParamFalse = 0;
        if (SuppressDeactivation && m.Msg is WM_NCACTIVATE && m.WParam is WParamFalse)
        {
            return;
        }
        base.WndProc(ref m);
    }

    public void Deactivate()
    {
        var m = Message.Create(Handle, WM_NCACTIVATE, IntPtr.Zero, IntPtr.Zero);
        WndProc(ref m);
    }

    public void Dispose()
    {
        if (Handle != IntPtr.Zero)
        {
            ReleaseHandle();
        }
    }
}
