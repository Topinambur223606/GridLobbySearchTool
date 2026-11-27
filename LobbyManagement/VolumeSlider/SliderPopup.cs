using System;
using System.Windows.Forms;

namespace LobbyManagement.VolumeSlider;

class SliderPopup
{
    private PopupForm _popup;

    public int Value { get; set; }
    public event EventHandler ValueCommitted;

    public void Attach(Button button)
    {
        button.MouseDown += OnBtnMouseDown;
        button.MouseUp += OnBtnMouseUp;
    }

    public void Detach(Button button)
    {
        button.MouseDown -= OnBtnMouseDown;
        button.MouseUp -= OnBtnMouseUp;
    }

    private void OnBtnMouseDown(object s, MouseEventArgs e)
    {
        if (e.Button is MouseButtons.Right && _popup is null && s is Button b)
        {
            Show(b);
        }
    }

    private void OnBtnMouseUp(object s, MouseEventArgs e)
    {
        if (e.Button is MouseButtons.Right)
        {
            _popup?.Complete(cancelled: false);
        }
    }

    public void Cancel()
    {
        _popup?.Complete(cancelled: true);
    }

    private void Show(Button button)
    {
        var popup = new PopupForm(button.FindForm()) { Value = this.Value };
        _popup = popup;
        popup.FormClosed += OnPopupClosed;
        try
        {
            popup.ShowWithThumbUnderCursor();
            popup.BeginInvoke(() =>
            {
                if (popup.IsDone || popup.IsDisposed)
                {
                    return;
                }
                popup.BeginDrag();
            });
        }
        catch
        {
            _popup = null;
            popup.Dispose();
            throw;
        }
    }

    private void OnPopupClosed(object sender, EventArgs e)
    {
        if (sender is not PopupForm popup)
        {
            return;
        }
        _popup = null;
        if (popup.Cancelled)
        {
            return;
        }
        if (Value != popup.Value)
        {
            Value = popup.Value;
            ValueCommitted?.Invoke(this, EventArgs.Empty);
        }
    }
}
