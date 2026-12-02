#if ANDROID
using System;
using System.Collections.Generic;
using System.IO;
using AG = Android.Graphics;

namespace System.Drawing
{
    public enum FontStyle { Regular = 0, Bold = 1, Italic = 2, Underline = 4, Strikeout = 8 }
    public enum StringAlignment { Near = 0, Center = 1, Far = 2 }
    public enum GraphicsUnit { World = 0, Display = 1, Pixel = 2, Point = 3 }

    public class StringFormat : IDisposable
    {
        public StringAlignment Alignment { get; set; }
        public StringAlignment LineAlignment { get; set; }
        public StringFormat() { Alignment = StringAlignment.Near; LineAlignment = StringAlignment.Near; }
        public void Dispose() { }
    }

    public class Font : IDisposable
    {
        private static readonly AG.Typeface[] _cachedTypefaces = new AG.Typeface[4];
        public string Name { get; private set; }
        public float Size { get; private set; }
        public FontStyle Style { get; private set; }
        internal AG.Typeface Typeface { get; private set; }

        public Font(string familyName, float emSize, FontStyle style = FontStyle.Regular, GraphicsUnit unit = GraphicsUnit.Point)
        {
            Name = familyName ?? "sans-serif";
            Size = emSize;
            Style = style;
            int idx = 0;
            AG.TypefaceStyle ts = AG.TypefaceStyle.Normal;
            if ((style & FontStyle.Bold) != 0 && (style & FontStyle.Italic) != 0) { ts = AG.TypefaceStyle.BoldItalic; idx = 3; }
            else if ((style & FontStyle.Bold) != 0) { ts = AG.TypefaceStyle.Bold; idx = 1; }
            else if ((style & FontStyle.Italic) != 0) { ts = AG.TypefaceStyle.Italic; idx = 2; }
            if (_cachedTypefaces[idx] == null)
                _cachedTypefaces[idx] = AG.Typeface.Create(AG.Typeface.SansSerif, ts);
            Typeface = _cachedTypefaces[idx];
        }

        public float GetHeight() { return Size * 1.45f; }
        public void Dispose() { }
    }

    public abstract class Brush : IDisposable
    {
        internal abstract void ApplyToPaint(AG.Paint paint);
        public virtual void Dispose() { }
    }

    public class SolidBrush : Brush
    {
        public Color Color { get; set; }
        public SolidBrush(Color color) { Color = color; }
        internal override void ApplyToPaint(AG.Paint paint)
        {
            paint.SetShader(null);
            paint.Color = new AG.Color(Color.R, Color.G, Color.B, Color.A);
        }
    }

    public static class Brushes
    {
        public static Brush White { get { return new SolidBrush(Color.White); } }
        public static Brush Black { get { return new SolidBrush(Color.Black); } }
        public static Brush Gold { get { return new SolidBrush(Color.Gold); } }
        public static Brush Yellow { get { return new SolidBrush(Color.Yellow); } }
        public static Brush LightYellow { get { return new SolidBrush(Color.LightYellow); } }
        public static Brush Orange { get { return new SolidBrush(Color.Orange); } }
        public static Brush Red { get { return new SolidBrush(Color.Red); } }
        public static Brush Lime { get { return new SolidBrush(Color.Lime); } }
        public static Brush LightGreen { get { return new SolidBrush(Color.LightGreen); } }
        public static Brush ForestGreen { get { return new SolidBrush(Color.ForestGreen); } }
        public static Brush SkyBlue { get { return new SolidBrush(Color.SkyBlue); } }
        public static Brush LightSkyBlue { get { return new SolidBrush(Color.LightSkyBlue); } }
        public static Brush DodgerBlue { get { return new SolidBrush(Color.DodgerBlue); } }
        public static Brush Gray { get { return new SolidBrush(Color.Gray); } }
        public static Brush LightGray { get { return new SolidBrush(Color.LightGray); } }
        public static Brush DarkSlateGray { get { return new SolidBrush(Color.DarkSlateGray); } }
        public static Brush SaddleBrown { get { return new SolidBrush(Color.SaddleBrown); } }
        public static Brush BurlyWood { get { return new SolidBrush(Color.BurlyWood); } }
        public static Brush DarkGoldenrod { get { return new SolidBrush(Color.DarkGoldenrod); } }
        public static Brush Transparent { get { return new SolidBrush(Color.Transparent); } }
        public static Brush Bisque { get { return new SolidBrush(Color.Bisque); } }
        public static Brush Coral { get { return new SolidBrush(Color.Coral); } }
        public static Brush CornflowerBlue { get { return new SolidBrush(Color.CornflowerBlue); } }
        public static Brush Crimson { get { return new SolidBrush(Color.Crimson); } }
        public static Brush Cyan { get { return new SolidBrush(Color.Cyan); } }
        public static Brush DeepSkyBlue { get { return new SolidBrush(Color.DeepSkyBlue); } }
        public static Brush DimGray { get { return new SolidBrush(Color.DimGray); } }
        public static Brush Firebrick { get { return new SolidBrush(Color.Firebrick); } }
        public static Brush Goldenrod { get { return new SolidBrush(Color.Goldenrod); } }
        public static Brush HotPink { get { return new SolidBrush(Color.HotPink); } }
        public static Brush IndianRed { get { return new SolidBrush(Color.IndianRed); } }
        public static Brush Khaki { get { return new SolidBrush(Color.Khaki); } }
        public static Brush LightCyan { get { return new SolidBrush(Color.LightCyan); } }
        public static Brush LightGoldenrodYellow { get { return new SolidBrush(Color.LightGoldenrodYellow); } }
        public static Brush LimeGreen { get { return new SolidBrush(Color.LimeGreen); } }
        public static Brush OrangeRed { get { return new SolidBrush(Color.OrangeRed); } }
        public static Brush Peru { get { return new SolidBrush(Color.Peru); } }
        public static Brush Plum { get { return new SolidBrush(Color.Plum); } }
        public static Brush RoyalBlue { get { return new SolidBrush(Color.RoyalBlue); } }
        public static Brush Salmon { get { return new SolidBrush(Color.Salmon); } }
        public static Brush SeaGreen { get { return new SolidBrush(Color.SeaGreen); } }
        public static Brush Sienna { get { return new SolidBrush(Color.Sienna); } }
        public static Brush Silver { get { return new SolidBrush(Color.Silver); } }
        public static Brush SlateGray { get { return new SolidBrush(Color.SlateGray); } }
        public static Brush SteelBlue { get { return new SolidBrush(Color.SteelBlue); } }
        public static Brush Tan { get { return new SolidBrush(Color.Tan); } }
        public static Brush Tomato { get { return new SolidBrush(Color.Tomato); } }
        public static Brush Turquoise { get { return new SolidBrush(Color.Turquoise); } }
        public static Brush Wheat { get { return new SolidBrush(Color.Wheat); } }
        public static Brush WhiteSmoke { get { return new SolidBrush(Color.WhiteSmoke); } }
    }

    public class Pen : IDisposable
    {
        public Color Color { get; set; }
        public float Width { get; set; }
        public Drawing2D.DashStyle DashStyle { get; set; }
        public Pen(Color color, float width = 1f) { Color = color; Width = width; }
        public Pen(Brush brush, float width = 1f)
        {
            SolidBrush sb = brush as SolidBrush;
            Color = sb != null ? sb.Color : Color.White;
            Width = width;
        }
        public void Dispose() { }
    }

    public static class Pens
    {
        public static Pen White { get { return new Pen(Color.White, 1f); } }
        public static Pen Black { get { return new Pen(Color.Black, 1f); } }
        public static Pen Gold { get { return new Pen(Color.Gold, 1f); } }
        public static Pen Yellow { get { return new Pen(Color.Yellow, 1f); } }
        public static Pen Red { get { return new Pen(Color.Red, 1f); } }
        public static Pen Lime { get { return new Pen(Color.Lime, 1f); } }
        public static Pen SaddleBrown { get { return new Pen(Color.SaddleBrown, 1f); } }
        public static Pen Gray { get { return new Pen(Color.Gray, 1f); } }
        public static Pen BurlyWood { get { return new Pen(Color.BurlyWood, 1f); } }
        public static Pen Crimson { get { return new Pen(Color.Crimson, 1f); } }
        public static Pen DarkGray { get { return new Pen(Color.DarkGray, 1f); } }
        public static Pen DimGray { get { return new Pen(Color.DimGray, 1f); } }
        public static Pen Goldenrod { get { return new Pen(Color.Goldenrod, 1f); } }
        public static Pen SandyBrown { get { return new Pen(Color.SandyBrown, 1f); } }
        public static Pen Silver { get { return new Pen(Color.Silver, 1f); } }
        public static Pen SlateGray { get { return new Pen(Color.SlateGray, 1f); } }
        public static Pen Wheat { get { return new Pen(Color.Wheat, 1f); } }
    }

    public abstract class Image : IDisposable
    {
        internal AG.Bitmap NativeBitmap { get; set; }
        public int Width { get { return NativeBitmap != null ? NativeBitmap.Width : 0; } }
        public int Height { get { return NativeBitmap != null ? NativeBitmap.Height : 0; } }
        public Size Size { get { return new Size(Width, Height); } }

        public static Image FromFile(string path)
        {
            return new Bitmap(path);
        }

        public static Image FromStream(Stream stream)
        {
            AG.Bitmap bmp = AG.BitmapFactory.DecodeStream(stream);
            return new Bitmap(bmp);
        }

        public void Dispose()
        {
            if (NativeBitmap != null && !NativeBitmap.IsRecycled)
            {
                NativeBitmap.Recycle();
                NativeBitmap.Dispose();
                NativeBitmap = null;
            }
        }
    }

    public class Bitmap : Image
    {
        public Bitmap(int width, int height)
        {
            NativeBitmap = AG.Bitmap.CreateBitmap(Math.Max(1, width), Math.Max(1, height), AG.Bitmap.Config.Argb8888);
        }

        public Bitmap(int width, int height, Imaging.PixelFormat format) : this(width, height) { }

        public Bitmap(string path)
        {
            AG.BitmapFactory.Options opts = new AG.BitmapFactory.Options { InScaled = false, InPreferredConfig = AG.Bitmap.Config.Argb8888 };
            NativeBitmap = AG.BitmapFactory.DecodeFile(path, opts);
        }

        public Bitmap(Stream stream)
        {
            AG.BitmapFactory.Options opts = new AG.BitmapFactory.Options { InScaled = false, InPreferredConfig = AG.Bitmap.Config.Argb8888 };
            NativeBitmap = AG.BitmapFactory.DecodeStream(stream, null, opts);
        }

        internal Bitmap(AG.Bitmap native)
        {
            NativeBitmap = native;
        }

        public Color GetPixel(int x, int y)
        {
            if (NativeBitmap == null) return Color.Transparent;
            int px = NativeBitmap.GetPixel(x, y);
            return Color.FromArgb((px >> 24) & 0xFF, (px >> 16) & 0xFF, (px >> 8) & 0xFF, px & 0xFF);
        }

        public void SetPixel(int x, int y, Color c)
        {
            if (NativeBitmap == null) return;
            NativeBitmap.SetPixel(x, y, new AG.Color(c.R, c.G, c.B, c.A));
        }

        public void MakeTransparent() { }
        public void MakeTransparent(Color transparentColor) { }

        public Imaging.BitmapData LockBits(Rectangle rect, Imaging.ImageLockMode flags, Imaging.PixelFormat format)
        {
            int w = Width;
            int h = Height;
            int stride = w * 4;
            IntPtr ptr = System.Runtime.InteropServices.Marshal.AllocHGlobal(Math.Max(4, stride * h));
            if (NativeBitmap != null)
            {
                int[] px = new int[w * h];
                NativeBitmap.GetPixels(px, 0, w, 0, 0, w, h);
                System.Runtime.InteropServices.Marshal.Copy(px, 0, ptr, px.Length);
            }
            return new Imaging.BitmapData { Width = w, Height = h, Stride = stride, Scan0 = ptr, PixelFormat = format };
        }

        public void UnlockBits(Imaging.BitmapData data)
        {
            if (data == null || data.Scan0 == IntPtr.Zero) return;
            try
            {
                if (NativeBitmap != null && data.Width > 0 && data.Height > 0)
                {
                    int[] px = new int[data.Width * data.Height];
                    System.Runtime.InteropServices.Marshal.Copy(data.Scan0, px, 0, px.Length);
                    NativeBitmap.SetPixels(px, 0, data.Width, 0, 0, data.Width, data.Height);
                }
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(data.Scan0);
                data.Scan0 = IntPtr.Zero;
            }
        }
    }

    public class Graphics : IDisposable
    {
        internal AG.Canvas Canvas { get; private set; }
        private readonly AG.Matrix _baseMatrix = new AG.Matrix();
        private readonly AG.Matrix _tmpMatrix = new AG.Matrix();
        private readonly AG.Rect _tmpRect = new AG.Rect();
        private readonly AG.RectF _tmpRectF = new AG.RectF();
        private readonly AG.Path _tmpPath = new AG.Path();
        private readonly float[] _polySrc = new float[6];
        private readonly float[] _polyDst = new float[6];
        private readonly AG.Paint _fillPaint;
        private readonly AG.Paint _strokePaint;
        private readonly AG.Paint _textPaint;
        private readonly AG.Paint _bmpPaint;
        private int _savedStateCount = 0;
        private int _clipSaveCount = -1;

        public Drawing2D.SmoothingMode SmoothingMode { get; set; }
        public Drawing2D.InterpolationMode InterpolationMode { get; set; }
        public Drawing2D.PixelOffsetMode PixelOffsetMode { get; set; }
        public Drawing2D.CompositingMode CompositingMode { get; set; }
        public Drawing2D.CompositingQuality CompositingQuality { get; set; }
        public Text.TextRenderingHint TextRenderingHint { get; set; }

        public Graphics(AG.Canvas canvas)
        {
            _fillPaint = new AG.Paint { AntiAlias = false };
            _fillPaint.SetStyle(AG.Paint.Style.Fill);
            _strokePaint = new AG.Paint { AntiAlias = false };
            _strokePaint.SetStyle(AG.Paint.Style.Stroke);
            _textPaint = new AG.Paint { AntiAlias = true };
            _textPaint.SetStyle(AG.Paint.Style.Fill);
            // Crisp pixel-art rendering: FilterBitmap = false (nearest-neighbor)!
            _bmpPaint = new AG.Paint { AntiAlias = false, FilterBitmap = false, Dither = false };
            AttachCanvas(canvas);
        }

        /// <summary>Rebinds this pooled Graphics wrapper to the current frame's hardware Canvas (zero per-frame Paint/Matrix allocations!).</summary>
        public void AttachCanvas(AG.Canvas canvas)
        {
            Canvas = canvas;
            _clipSaveCount = -1;
            if (canvas != null)
                _baseMatrix.Set(canvas.Matrix);
        }

        internal void DrawNativeBitmapWithPaint(AG.Bitmap bmp, float x, float y, float w, float h, AG.Paint paint)
        {
            if (bmp == null || Canvas == null || paint == null) return;
            _tmpRectF.Set(x, y, x + w, y + h);
            Canvas.DrawBitmap(bmp, null, _tmpRectF, paint);
        }

        public static Graphics FromImage(Image img)
        {
            return new Graphics(new AG.Canvas(img.NativeBitmap));
        }

        public Drawing2D.GraphicsState Save()
        {
            _savedStateCount++;
            return new Drawing2D.GraphicsState(Canvas.Save());
        }

        public void Restore(Drawing2D.GraphicsState state)
        {
            if (state != null) Canvas.RestoreToCount(state.Count);
        }

        public void TranslateTransform(float dx, float dy) { Canvas.Translate(dx, dy); }
        public void ScaleTransform(float sx, float sy) { Canvas.Scale(sx, sy); }
        public void RotateTransform(float angle) { Canvas.Rotate(angle); }
        public void ResetTransform()
        {
            Canvas.Matrix = _baseMatrix;
        }

        public void SetClip(Rectangle rect)
        {
            if (Canvas == null) return;
            if (_clipSaveCount >= 0)
            {
                Canvas.RestoreToCount(_clipSaveCount);
                _clipSaveCount = -1;
            }
            _clipSaveCount = Canvas.Save();
            Canvas.ClipRect(rect.X, rect.Y, rect.Right, rect.Bottom);
        }

        public void SetClip(RectangleF rect)
        {
            if (Canvas == null) return;
            if (_clipSaveCount >= 0)
            {
                Canvas.RestoreToCount(_clipSaveCount);
                _clipSaveCount = -1;
            }
            _clipSaveCount = Canvas.Save();
            Canvas.ClipRect(rect.X, rect.Y, rect.Right, rect.Bottom);
        }

        public void ResetClip()
        {
            if (Canvas == null) return;
            if (_clipSaveCount >= 0)
            {
                Canvas.RestoreToCount(_clipSaveCount);
                _clipSaveCount = -1;
                Canvas.Matrix = _baseMatrix;
            }
        }

        public void Clear(Color color)
        {
            Canvas.DrawColor(new AG.Color(color.R, color.G, color.B, color.A), AG.PorterDuff.Mode.Src);
        }

        public void FillRectangle(Brush brush, float x, float y, float w, float h)
        {
            if (brush == null) return;
            brush.ApplyToPaint(_fillPaint);
            Canvas.DrawRect(x, y, x + w, y + h, _fillPaint);
        }
        public void FillRectangle(Brush brush, Rectangle r) { FillRectangle(brush, r.X, r.Y, r.Width, r.Height); }
        public void FillRectangle(Brush brush, RectangleF r) { FillRectangle(brush, r.X, r.Y, r.Width, r.Height); }

        public void DrawRectangle(Pen pen, float x, float y, float w, float h)
        {
            if (pen == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            Canvas.DrawRect(x, y, x + w, y + h, _strokePaint);
        }
        public void DrawRectangle(Pen pen, Rectangle r) { DrawRectangle(pen, r.X, r.Y, r.Width, r.Height); }
        public void DrawRectangle(Pen pen, RectangleF r) { DrawRectangle(pen, r.X, r.Y, r.Width, r.Height); }

        public void FillEllipse(Brush brush, float x, float y, float w, float h)
        {
            if (brush == null) return;
            brush.ApplyToPaint(_fillPaint);
            Canvas.DrawOval(new AG.RectF(x, y, x + w, y + h), _fillPaint);
        }
        public void FillEllipse(Brush brush, Rectangle r) { FillEllipse(brush, r.X, r.Y, r.Width, r.Height); }
        public void FillEllipse(Brush brush, RectangleF r) { FillEllipse(brush, r.X, r.Y, r.Width, r.Height); }

        public void DrawEllipse(Pen pen, float x, float y, float w, float h)
        {
            if (pen == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            Canvas.DrawOval(new AG.RectF(x, y, x + w, y + h), _strokePaint);
        }
        public void DrawEllipse(Pen pen, Rectangle r) { DrawEllipse(pen, r.X, r.Y, r.Width, r.Height); }

        public void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
        {
            if (pen == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            Canvas.DrawLine(x1, y1, x2, y2, _strokePaint);
        }
        public void DrawLine(Pen pen, Point p1, Point p2) { DrawLine(pen, p1.X, p1.Y, p2.X, p2.Y); }
        public void DrawLine(Pen pen, PointF p1, PointF p2) { DrawLine(pen, p1.X, p1.Y, p2.X, p2.Y); }

        public void DrawArc(Pen pen, float x, float y, float w, float h, float startAngle, float sweepAngle)
        {
            if (pen == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            Canvas.DrawArc(new AG.RectF(x, y, x + w, y + h), startAngle, sweepAngle, false, _strokePaint);
        }
        public void DrawArc(Pen pen, Rectangle rect, float startAngle, float sweepAngle) { DrawArc(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle); }
        public void DrawArc(Pen pen, RectangleF rect, float startAngle, float sweepAngle) { DrawArc(pen, rect.X, rect.Y, rect.Width, rect.Height, startAngle, sweepAngle); }

        public void FillPie(Brush brush, float x, float y, float w, float h, float startAngle, float sweepAngle)
        {
            if (brush == null) return;
            brush.ApplyToPaint(_fillPaint);
            Canvas.DrawArc(new AG.RectF(x, y, x + w, y + h), startAngle, sweepAngle, true, _fillPaint);
        }
        public void FillPie(Brush brush, Rectangle r, float startAngle, float sweepAngle) { FillPie(brush, r.X, r.Y, r.Width, r.Height, startAngle, sweepAngle); }

        public void DrawBezier(Pen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
        {
            if (pen == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            using (AG.Path p = new AG.Path())
            {
                p.MoveTo(x1, y1);
                p.CubicTo(x2, y2, x3, y3, x4, y4);
                Canvas.DrawPath(p, _strokePaint);
            }
        }
        public void DrawBezier(Pen pen, PointF p1, PointF p2, PointF p3, PointF p4) { DrawBezier(pen, p1.X, p1.Y, p2.X, p2.Y, p3.X, p3.Y, p4.X, p4.Y); }
        public void DrawBezier(Pen pen, Point p1, Point p2, Point p3, Point p4) { DrawBezier(pen, p1.X, p1.Y, p2.X, p2.Y, p3.X, p3.Y, p4.X, p4.Y); }

        public void DrawLines(Pen pen, PointF[] points)
        {
            if (pen == null || points == null || points.Length < 2) return;
            for (int i = 0; i < points.Length - 1; i++) DrawLine(pen, points[i], points[i + 1]);
        }
        public void DrawLines(Pen pen, Point[] points)
        {
            if (pen == null || points == null || points.Length < 2) return;
            for (int i = 0; i < points.Length - 1; i++) DrawLine(pen, points[i], points[i + 1]);
        }

        public void DrawPolygon(Pen pen, Point[] points)
        {
            if (points == null) return;
            PointF[] pf = new PointF[points.Length];
            for (int i = 0; i < points.Length; i++) pf[i] = new PointF(points[i].X, points[i].Y);
            DrawPolygon(pen, pf);
        }

        public void DrawImageUnscaled(Image img, int x, int y) { DrawImage(img, x, y); }
        public void DrawImage(Image img, Point[] destPoints)
        {
            if (img == null || img.NativeBitmap == null || destPoints == null || destPoints.Length < 3) return;
            DrawImage(img, new[] {
                new PointF(destPoints[0].X, destPoints[0].Y),
                new PointF(destPoints[1].X, destPoints[1].Y),
                new PointF(destPoints[2].X, destPoints[2].Y)
            });
        }
        public void DrawImage(Image img, PointF[] destPoints)
        {
            if (img == null || img.NativeBitmap == null || destPoints == null || destPoints.Length < 3) return;
            // Exact 3-point affine matrix using pooled _tmpMatrix & arrays (zero per-frame JNI allocations!)
            _bmpPaint.SetColorFilter(null);
            _bmpPaint.Alpha = 255;
            _polySrc[0] = 0f; _polySrc[1] = 0f;
            _polySrc[2] = img.Width; _polySrc[3] = 0f;
            _polySrc[4] = 0f; _polySrc[5] = img.Height;
            _polyDst[0] = destPoints[0].X; _polyDst[1] = destPoints[0].Y;
            _polyDst[2] = destPoints[1].X; _polyDst[3] = destPoints[1].Y;
            _polyDst[4] = destPoints[2].X; _polyDst[5] = destPoints[2].Y;
            _tmpMatrix.Reset();
            _tmpMatrix.SetPolyToPoly(_polySrc, 0, _polyDst, 0, 3);
            Canvas.DrawBitmap(img.NativeBitmap, _tmpMatrix, _bmpPaint);
        }

        public void FillPolygon(Brush brush, PointF[] points)
        {
            if (brush == null || points == null || points.Length < 3) return;
            brush.ApplyToPaint(_fillPaint);
            using (AG.Path path = new AG.Path())
            {
                path.MoveTo(points[0].X, points[0].Y);
                for (int i = 1; i < points.Length; i++) path.LineTo(points[i].X, points[i].Y);
                path.Close();
                Canvas.DrawPath(path, _fillPaint);
            }
        }

        public void FillPolygon(Brush brush, Point[] points)
        {
            if (points == null) return;
            PointF[] pf = new PointF[points.Length];
            for (int i = 0; i < points.Length; i++) pf[i] = new PointF(points[i].X, points[i].Y);
            FillPolygon(brush, pf);
        }

        public void DrawPolygon(Pen pen, PointF[] points)
        {
            if (pen == null || points == null || points.Length < 3) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            using (AG.Path path = new AG.Path())
            {
                path.MoveTo(points[0].X, points[0].Y);
                for (int i = 1; i < points.Length; i++) path.LineTo(points[i].X, points[i].Y);
                path.Close();
                Canvas.DrawPath(path, _strokePaint);
            }
        }

        public void FillPath(Brush brush, Drawing2D.GraphicsPath gpath)
        {
            if (brush == null || gpath == null) return;
            brush.ApplyToPaint(_fillPaint);
            Canvas.DrawPath(gpath.NativePath, _fillPaint);
        }

        public void DrawPath(Pen pen, Drawing2D.GraphicsPath gpath)
        {
            if (pen == null || gpath == null) return;
            _strokePaint.Color = new AG.Color(pen.Color.R, pen.Color.G, pen.Color.B, pen.Color.A);
            _strokePaint.StrokeWidth = Math.Max(1f, pen.Width);
            Canvas.DrawPath(gpath.NativePath, _strokePaint);
        }

        public void DrawImage(Image img, float x, float y, float w, float h)
        {
            if (img == null || img.NativeBitmap == null) return;
            _bmpPaint.SetColorFilter(null);
            _bmpPaint.Alpha = 255;
            _tmpRectF.Set(x, y, x + w, y + h);
            Canvas.DrawBitmap(img.NativeBitmap, null, _tmpRectF, _bmpPaint);
        }

        public void DrawImage(Image img, Rectangle dest) { DrawImage(img, dest.X, dest.Y, dest.Width, dest.Height); }
        public void DrawImage(Image img, RectangleF dest) { DrawImage(img, dest.X, dest.Y, dest.Width, dest.Height); }
        public void DrawImage(Image img, float x, float y) { if (img != null) DrawImage(img, x, y, img.Width, img.Height); }

        public void DrawImage(Image img, Rectangle dest, Rectangle src, GraphicsUnit unit)
        {
            if (img == null || img.NativeBitmap == null) return;
            _bmpPaint.SetColorFilter(null);
            _bmpPaint.Alpha = 255;
            _tmpRect.Set(src.X, src.Y, src.Right, src.Bottom);
            _tmpRectF.Set(dest.X, dest.Y, dest.Right, dest.Bottom);
            Canvas.DrawBitmap(img.NativeBitmap, _tmpRect, _tmpRectF, _bmpPaint);
        }

        public void DrawImage(Image img, Rectangle dest, int srcX, int srcY, int srcW, int srcH, GraphicsUnit unit, Imaging.ImageAttributes attrs = null)
        {
            if (img == null || img.NativeBitmap == null) return;
            _bmpPaint.SetColorFilter(null);
            _bmpPaint.Alpha = 255;
            if (attrs != null && attrs.ColorMatrix != null)
            {
                _bmpPaint.Alpha = Math.Max(0, Math.Min(255, (int)(attrs.ColorMatrix.Matrix33 * 255f)));
            }
            _tmpRect.Set(srcX, srcY, srcX + srcW, srcY + srcH);
            _tmpRectF.Set(dest.X, dest.Y, dest.Right, dest.Bottom);
            Canvas.DrawBitmap(img.NativeBitmap, _tmpRect, _tmpRectF, _bmpPaint);
            _bmpPaint.Alpha = 255;
        }

        public SizeF MeasureString(string text, Font font)
        {
            if (string.IsNullOrEmpty(text) || font == null) return new SizeF(0, 0);
            _textPaint.TextSize = font.Size * 1.33f;
            _textPaint.SetTypeface(font.Typeface);
            float w = _textPaint.MeasureText(text);
            return new SizeF(w, font.Size * 1.55f);
        }

        public SizeF MeasureString(string text, Font font, int maxWidth)
        {
            SizeF s = MeasureString(text, font);
            if (maxWidth > 0 && s.Width > maxWidth)
            {
                int lines = (int)Math.Ceiling(s.Width / maxWidth);
                return new SizeF(maxWidth, s.Height * Math.Max(1, lines));
            }
            return s;
        }

        public void DrawString(string s, Font font, Brush brush, float x, float y, StringFormat fmt = null)
        {
            if (string.IsNullOrEmpty(s) || font == null || brush == null) return;
            brush.ApplyToPaint(_textPaint);
            _textPaint.TextSize = font.Size * 1.33f;
            _textPaint.SetTypeface(font.Typeface);
            _textPaint.TextAlign = fmt != null && fmt.Alignment == StringAlignment.Center
                ? AG.Paint.Align.Center
                : (fmt != null && fmt.Alignment == StringAlignment.Far ? AG.Paint.Align.Right : AG.Paint.Align.Left);

            float baseline = y + font.Size * 1.15f;
            string[] lines = s.Split('\n');
            float lineH = font.Size * 1.48f;
            for (int i = 0; i < lines.Length; i++)
                Canvas.DrawText(lines[i], x, baseline + i * lineH, _textPaint);
        }

        public void DrawString(string s, Font font, Brush brush, RectangleF rect, StringFormat fmt = null)
        {
            if (string.IsNullOrEmpty(s) || font == null || brush == null) return;
            brush.ApplyToPaint(_textPaint);
            _textPaint.TextSize = font.Size * 1.33f;
            _textPaint.SetTypeface(font.Typeface);
            _textPaint.TextAlign = fmt != null && fmt.Alignment == StringAlignment.Center
                ? AG.Paint.Align.Center
                : (fmt != null && fmt.Alignment == StringAlignment.Far ? AG.Paint.Align.Right : AG.Paint.Align.Left);

            float maxW = Math.Max(20f, rect.Width);
            List<string> wrapped = new List<string>();
            string[] paragraphs = s.Split('\n');
            for (int p = 0; p < paragraphs.Length; p++)
            {
                string para = paragraphs[p];
                if (string.IsNullOrEmpty(para)) { wrapped.Add(""); continue; }
                string[] words = para.Split(' ');
                string line = "";
                for (int w = 0; w < words.Length; w++)
                {
                    string cand = string.IsNullOrEmpty(line) ? words[w] : (line + " " + words[w]);
                    if (!string.IsNullOrEmpty(line) && _textPaint.MeasureText(cand) > maxW)
                    {
                        wrapped.Add(line);
                        line = words[w];
                    }
                    else
                    {
                        line = cand;
                    }
                }
                if (!string.IsNullOrEmpty(line)) wrapped.Add(line);
            }

            float lineH = font.Size * 1.48f;
            float x = rect.X;
            if (fmt != null && fmt.Alignment == StringAlignment.Center) x = rect.X + rect.Width * 0.5f;
            else if (fmt != null && fmt.Alignment == StringAlignment.Far) x = rect.Right;

            float startY = rect.Y;
            if (fmt != null && fmt.LineAlignment == StringAlignment.Center)
                startY = rect.Y + Math.Max(0f, (rect.Height - wrapped.Count * lineH) * 0.5f);

            float baseline = startY + font.Size * 1.15f;
            for (int i = 0; i < wrapped.Count; i++)
            {
                float ly = baseline + i * lineH;
                if (rect.Height > 0 && (startY + i * lineH) > rect.Bottom - font.Size * 0.4f) break;
                Canvas.DrawText(wrapped[i], x, ly, _textPaint);
            }
        }

        public void DrawString(string s, Font font, Brush brush, Rectangle rect, StringFormat fmt = null)
        {
            DrawString(s, font, brush, new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), fmt);
        }

        public void Dispose()
        {
            if (_baseMatrix != null) _baseMatrix.Dispose();
            _fillPaint.Dispose();
            _strokePaint.Dispose();
            _textPaint.Dispose();
            _bmpPaint.Dispose();
        }
    }

    namespace Drawing2D
    {
        public enum SmoothingMode { Default, HighSpeed, HighQuality, None, AntiAlias }
        public enum InterpolationMode { Default, Low, High, Bilinear, Bicubic, NearestNeighbor, HighQualityBilinear, HighQualityBicubic }
        public enum PixelOffsetMode { Default, HighSpeed, HighQuality, None, Half }
        public enum CompositingMode { SourceOver, SourceCopy }
        public enum CompositingQuality { Default, HighSpeed, HighQuality, GammaCorrected, AssumeLinear }
        public enum LinearGradientMode { Horizontal = 0, Vertical = 1, ForwardDiagonal = 2, BackwardDiagonal = 3 }
        public enum DashStyle { Solid, Dash, Dot, DashDot, DashDotDot }

        public class GraphicsState
        {
            internal int Count { get; private set; }
            internal GraphicsState(int count) { Count = count; }
        }

        public class GraphicsPath : IDisposable
        {
            internal AG.Path NativePath { get; private set; }
            public GraphicsPath() { NativePath = new AG.Path(); }
            public void AddArc(float x, float y, float w, float h, float startAngle, float sweepAngle)
            {
                NativePath.ArcTo(new AG.RectF(x, y, x + w, y + h), startAngle, sweepAngle);
            }
            public void AddEllipse(float x, float y, float w, float h)
            {
                NativePath.AddOval(new AG.RectF(x, y, x + w, y + h), AG.Path.Direction.Cw);
            }
            public void AddEllipse(Rectangle r) { AddEllipse(r.X, r.Y, r.Width, r.Height); }
            public void AddRectangle(Rectangle r) { NativePath.AddRect(r.X, r.Y, r.Right, r.Bottom, AG.Path.Direction.Cw); }
            public void AddLine(float x1, float y1, float x2, float y2) { NativePath.LineTo(x2, y2); }
            public void CloseFigure() { NativePath.Close(); }
            public void Dispose() { NativePath.Dispose(); }
        }

        public class LinearGradientBrush : Brush
        {
            private readonly AG.LinearGradient _shader;
            public LinearGradientBrush(Rectangle rect, Color c1, Color c2, LinearGradientMode mode)
                : this(new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), c1, c2, mode) { }

            public LinearGradientBrush(RectangleF rect, Color c1, Color c2, LinearGradientMode mode)
            {
                float x1 = rect.X, y1 = rect.Y, x2 = rect.Right, y2 = rect.Bottom;
                if (mode == LinearGradientMode.Horizontal) { y2 = y1; }
                else if (mode == LinearGradientMode.Vertical) { x2 = x1; }
                _shader = new AG.LinearGradient(x1, y1, x2, y2,
                    new AG.Color(c1.R, c1.G, c1.B, c1.A),
                    new AG.Color(c2.R, c2.G, c2.B, c2.A),
                    AG.Shader.TileMode.Clamp);
            }

            internal override void ApplyToPaint(AG.Paint paint) { paint.SetShader(_shader); }
            public override void Dispose() { _shader.Dispose(); }
        }

        public class PathGradientBrush : Brush
        {
            public Color CenterColor { get; set; }
            public Color[] SurroundColors { get; set; }
            public PointF CenterPoint { get; set; }
            private readonly AG.RectF _bounds;

            public PathGradientBrush(GraphicsPath path)
            {
                _bounds = new AG.RectF();
                path.NativePath.ComputeBounds(_bounds, true);
                CenterPoint = new PointF(_bounds.CenterX(), _bounds.CenterY());
                CenterColor = Color.White;
                SurroundColors = new[] { Color.Transparent };
            }

            internal override void ApplyToPaint(AG.Paint paint)
            {
                float rad = Math.Max(1f, Math.Max(_bounds.Width(), _bounds.Height()) * 0.5f);
                Color edge = (SurroundColors != null && SurroundColors.Length > 0) ? SurroundColors[0] : Color.Transparent;
                AG.RadialGradient rg = new AG.RadialGradient(CenterPoint.X, CenterPoint.Y, rad,
                    new AG.Color(CenterColor.R, CenterColor.G, CenterColor.B, CenterColor.A),
                    new AG.Color(edge.R, edge.G, edge.B, edge.A),
                    AG.Shader.TileMode.Clamp);
                paint.SetShader(rg);
            }
        }
    }

    namespace Imaging
    {
        public enum PixelFormat { Format32bppArgb, Format32bppPArgb, Format24bppRgb }
        public enum ImageLockMode { ReadOnly, WriteOnly, ReadWrite }

        public class BitmapData
        {
            public int Width { get; set; }
            public int Height { get; set; }
            public int Stride { get; set; }
            public IntPtr Scan0 { get; set; }
            public PixelFormat PixelFormat { get; set; }
        }

        public class ColorMatrix
        {
            public float Matrix00 { get; set; }
            public float Matrix11 { get; set; }
            public float Matrix22 { get; set; }
            public float Matrix33 { get; set; }
            public float Matrix44 { get; set; }
            public ColorMatrix() { Matrix00 = 1f; Matrix11 = 1f; Matrix22 = 1f; Matrix33 = 1f; Matrix44 = 1f; }
            public ColorMatrix(float[][] m) : this()
            {
                if (m != null && m.Length >= 4 && m[3].Length >= 4) Matrix33 = m[3][3];
            }
        }

        public class ImageAttributes : IDisposable
        {
            internal ColorMatrix ColorMatrix { get; private set; }
            public void SetColorMatrix(ColorMatrix cm) { ColorMatrix = cm; }
            public void SetColorMatrix(ColorMatrix cm, ColorMatrixFlag flag, ColorAdjustType type) { ColorMatrix = cm; }
            public void Dispose() { }
        }

        public enum ColorMatrixFlag { Default }
        public enum ColorAdjustType { Default, Bitmap }
    }

    namespace Text
    {
        public enum TextRenderingHint { SystemDefault, SingleBitPerPixelGridFit, AntiAlias, AntiAliasGridFit, ClearTypeGridFit }
    }
}
#endif
