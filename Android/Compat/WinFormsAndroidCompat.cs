#if ANDROID
using System;
using System.Drawing;

namespace System.Windows.Forms
{
    public enum DialogResult { None = 0, OK = 1, Cancel = 2, Abort = 3, Retry = 4, Ignore = 5, Yes = 6, No = 7 }
    public enum MessageBoxButtons { OK = 0, OKCancel = 1, YesNoCancel = 3, YesNo = 4 }
    public enum MessageBoxIcon { None = 0, Error = 16, Question = 32, Warning = 48, Information = 64 }
    public enum FormBorderStyle { None = 0, FixedSingle = 1, Fixed3D = 2, FixedDialog = 3, Sizable = 4 }
    public enum FormWindowState { Normal = 0, Minimized = 1, Maximized = 2 }
    public enum FormStartPosition { Manual = 0, CenterScreen = 1, WindowsDefaultLocation = 2, WindowsDefaultBounds = 3, CenterParent = 4 }

    [Flags]
    public enum MouseButtons
    {
        None = 0,
        Left = 1048576,
        Right = 2097152,
        Middle = 4194304
    }

    public enum Keys
    {
        None = 0,
        Back = 8, Tab = 9, Return = 13, Enter = 13, ShiftKey = 16, ControlKey = 17, Escape = 27, Space = 32,
        Left = 37, Up = 38, Right = 39, Down = 40, Delete = 46,
        D0 = 48, D1 = 49, D2 = 50, D3 = 51, D4 = 52, D5 = 53, D6 = 54, D7 = 55, D8 = 56, D9 = 57,
        NumPad0 = 96, NumPad1 = 97, NumPad2 = 98, NumPad3 = 99, NumPad4 = 100, NumPad5 = 101, NumPad6 = 102, NumPad7 = 103, NumPad8 = 104, NumPad9 = 105,
        A = 65, B = 66, C = 67, D = 68, E = 69, F = 70, G = 71, H = 72, I = 73, J = 74, K = 75, L = 76, M = 77,
        N = 78, O = 79, P = 80, Q = 81, R = 82, S = 83, T = 84, U = 85, V = 86, W = 87, X = 88, Y = 89, Z = 90,
        F1 = 112, F2 = 113, F3 = 114, F4 = 115, F5 = 116, F6 = 117, F7 = 118, F8 = 119, F9 = 120, F10 = 121, F11 = 122, F12 = 123,
        Oemplus = 187, OemMinus = 189, Add = 107, Subtract = 109,
        Shift = 65536, Control = 131072, Alt = 262144
    }

    public class PaintEventArgs : EventArgs
    {
        public Graphics Graphics { get; private set; }
        public Rectangle ClipRectangle { get; private set; }
        public PaintEventArgs(Graphics g, Rectangle clip) { Graphics = g; ClipRectangle = clip; }
    }

    public class MouseEventArgs : EventArgs
    {
        public MouseButtons Button { get; private set; }
        public int Clicks { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
        public int Delta { get; private set; }
        public Point Location { get { return new Point(X, Y); } }
        public MouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta)
        {
            Button = button; Clicks = clicks; X = x; Y = y; Delta = delta;
        }
    }

    public class KeyEventArgs : EventArgs
    {
        public Keys KeyCode { get; private set; }
        public bool Shift { get; set; }
        public bool Control { get; set; }
        public bool Alt { get; set; }
        public bool Handled { get; set; }
        public bool SuppressKeyPress { get; set; }
        public KeyEventArgs(Keys keyCode) { KeyCode = keyCode; }
    }

    public class KeyPressEventArgs : EventArgs
    {
        public char KeyChar { get; set; }
        public bool Handled { get; set; }
        public KeyPressEventArgs(char keyChar) { KeyChar = keyChar; }
    }

    public class FormClosingEventArgs : EventArgs
    {
        public bool Cancel { get; set; }
    }

    public class FormClosedEventArgs : EventArgs { }

    public struct Message { public IntPtr HWnd; public int Msg; public IntPtr WParam; public IntPtr LParam; }

    public class Timer : IDisposable
    {
        public int Interval { get; set; }
        public bool Enabled { get; set; }
        public event EventHandler Tick;
        public void Start() { Enabled = true; }
        public void Stop() { Enabled = false; }
        public void FireTick() { if (Enabled && Tick != null) Tick(this, EventArgs.Empty); }
        public void Dispose() { Enabled = false; }
    }

    public static class MessageBox
    {
        public static Func<string, string, MessageBoxButtons, DialogResult> AndroidConfirmHandler;

        public static DialogResult Show(string text, string caption = "", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None)
        {
            if (AndroidConfirmHandler != null)
                return AndroidConfirmHandler(text, caption, buttons);
            return buttons == MessageBoxButtons.YesNo ? DialogResult.Yes : DialogResult.OK;
        }
    }

    public static class Application
    {
        public static void EnableVisualStyles() { }
        public static void SetCompatibleTextRenderingDefault(bool val) { }
        public static void Run(Form form) { }
        public static void Exit() { }
    }

    public class Form : IDisposable
    {
        public string Text { get; set; }
        public Size ClientSize { get; set; }
        public int Width { get { return ClientSize.Width; } set { ClientSize = new Size(value, ClientSize.Height); } }
        public int Height { get { return ClientSize.Height; } set { ClientSize = new Size(ClientSize.Width, value); } }
        public bool DoubleBuffered { get; set; }
        public bool KeyPreview { get; set; }
        public Color BackColor { get; set; }
        public FormBorderStyle FormBorderStyle { get; set; }
        public FormWindowState WindowState { get; set; }
        public FormStartPosition StartPosition { get; set; }
        public Rectangle Bounds { get; set; }
        public bool TopMost { get; set; }
        public bool MaximizeBox { get; set; }
        public bool MinimizeBox { get; set; }

        public Form()
        {
            ClientSize = new Size(1280, 720);
        }

        public void Invalidate() { }
        public void Close() { OnFormClosing(new FormClosingEventArgs()); }
        public void SetBounds(int x, int y, int w, int h) { ClientSize = new Size(w, h); }

        public void DispatchPaint(Graphics g) { OnPaint(new PaintEventArgs(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height))); }
        public void DispatchMouseDown(MouseButtons btn, int x, int y) { OnMouseDown(new MouseEventArgs(btn, 1, x, y, 0)); }
        public void DispatchMouseMove(MouseButtons btn, int x, int y) { OnMouseMove(new MouseEventArgs(btn, 0, x, y, 0)); }
        public void DispatchMouseUp(MouseButtons btn, int x, int y) { OnMouseUp(new MouseEventArgs(btn, 1, x, y, 0)); }
        public void DispatchKeyDown(Keys key) { OnKeyDown(new KeyEventArgs(key)); }
        public void DispatchKeyUp(Keys key) { OnKeyUp(new KeyEventArgs(key)); }
        public void DispatchKeyPress(char ch) { OnKeyPress(new KeyPressEventArgs(ch)); }

        protected virtual void OnPaint(PaintEventArgs e) { }
        protected virtual void OnMouseDown(MouseEventArgs e) { }
        protected virtual void OnMouseMove(MouseEventArgs e) { }
        protected virtual void OnMouseUp(MouseEventArgs e) { }
        protected virtual void OnMouseWheel(MouseEventArgs e) { }
        protected virtual void OnKeyDown(KeyEventArgs e) { }
        protected virtual void OnKeyUp(KeyEventArgs e) { }
        protected virtual void OnKeyPress(KeyPressEventArgs e) { }
        protected virtual void OnResize(EventArgs e) { }
        protected virtual void OnFormClosing(FormClosingEventArgs e) { }
        protected virtual void OnFormClosed(FormClosedEventArgs e) { }
        protected virtual bool ProcessCmdKey(ref Message msg, Keys keyData) { return false; }
        public virtual void Dispose() { }
    }
}
#endif
