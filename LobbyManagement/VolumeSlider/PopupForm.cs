using System;
using System.Drawing;
using System.Windows.Forms;

namespace LobbyManagement.VolumeSlider;

using static WinFormsDefinitions;

class PopupForm : Form
{
    private readonly Form _owner;

    public PopupTrackBar Slider { get; private set; }
    public bool IsDone { get; private set; }
    public bool Cancelled { get; private set; }

    public int Value
    {
        get => Slider.Value;
        set => Slider.Value = value;
    }

    public PopupForm(Form parent)
    {
        _owner = parent;
        Owner = parent;
        TopMost = parent is not null && parent.TopMost;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Padding = new(4);
        ClientSize = new(40, 124);

        Slider = new PopupTrackBar
        {
            Orientation = Orientation.Vertical,
            AutoSize = false,
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 100,
            TickFrequency = 10,
            TickStyle = TickStyle.BottomRight,
            TabStop = false
        };
        Slider.MouseUp += (s, e) =>
        {
            if (e.Button is MouseButtons.Right)
            {
                Complete(cancelled: false);
            }
        };
        //usually fires on focus lost
        Slider.MouseCaptureChanged += (s, e) => CompleteDeferred(cancelled: true);
        Controls.Add(Slider);

        if (parent != null)
        {
            parent.Deactivate += OnDeactivated;
            FormClosed += (s, e) => _owner.Deactivate -= OnDeactivated;
        }
        Deactivate += OnDeactivated;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
            return cp;
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!IsDone)
        {
            IsDone = true;
            Cancelled = true;
        }
        base.OnFormClosing(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ControlPaint.DrawBorder(e.Graphics, ClientRectangle, SystemColors.ActiveBorder, ButtonBorderStyle.Solid);
    }

    public void ShowWithThumbUnderCursor()
    {
        PerformLayout();
        Point c = Slider.GetThumbCenter();
        Point cursor = Cursor.Position;
        Location = new Point(cursor.X - (Slider.Left + c.X), cursor.Y - (Slider.Top + c.Y));
        Show();
    }

    public void BeginDrag()
    {
        bool needSuppress = _owner is not null && _owner.IsHandleCreated;
        using var activationHandler = needSuppress ? new ActivationHandler(_owner) { SuppressDeactivation = true } : null;
        Slider.BeginDrag();
    }

    private void OnDeactivated(object sender, EventArgs e)
    {
        if (IsDone || !IsHandleCreated || IsDisposed || Disposing)
        {
            return;
        }
        //probably won't even fire but just in case
        BeginInvoke(() =>
        {
            if (Form.ActiveForm is null)
            {
                Complete(cancelled: true);
            }
        });
    }

    private void CompleteDeferred(bool cancelled)
    {
        if (IsDone || !IsHandleCreated || IsDisposed || Disposing)
        {
            return;
        }
        BeginInvoke(() => Complete(cancelled));
    }

    public void Complete(bool cancelled)
    {
        if (IsDone)
        {
            return;
        }
        IsDone = true;
        Cancelled = cancelled;
        Slider.EndDrag();
        Close();
    }
}
