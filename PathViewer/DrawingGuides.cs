using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace PathViewer;

public sealed class DrawingGuides : FrameworkElement
{
    public static readonly DependencyProperty BoundsProperty = Register(nameof(Bounds), Rect.Empty);
    public static readonly DependencyProperty ZoomProperty = Register(nameof(Zoom), 1.0);
    public static readonly DependencyProperty PathMarginProperty = Register(nameof(PathMargin), 0.0);
    public static readonly DependencyProperty ShowOriginLinesProperty = Register(nameof(ShowOriginLines), false);
    public static readonly DependencyProperty ShowBoundingBoxProperty = Register(nameof(ShowBoundingBox), false);
    public static readonly DependencyProperty VisibleAreaProperty = Register(nameof(VisibleArea), Rect.Empty);

    private static readonly Pen OriginPen = CreatePen(Color.FromRgb(138, 148, 159));
    private static readonly Pen BoundsPen = CreatePen(Color.FromRgb(100, 139, 185));
    private static readonly Typeface LabelTypeface = new("Segoe UI");

    public Rect Bounds { get => (Rect)GetValue(BoundsProperty); set => SetValue(BoundsProperty, value); }
    public double Zoom { get => (double)GetValue(ZoomProperty); set => SetValue(ZoomProperty, value); }
    public double PathMargin { get => (double)GetValue(PathMarginProperty); set => SetValue(PathMarginProperty, value); }
    public bool ShowOriginLines { get => (bool)GetValue(ShowOriginLinesProperty); set => SetValue(ShowOriginLinesProperty, value); }
    public bool ShowBoundingBox { get => (bool)GetValue(ShowBoundingBoxProperty); set => SetValue(ShowBoundingBoxProperty, value); }
    public Rect VisibleArea { get => (Rect)GetValue(VisibleAreaProperty); set => SetValue(VisibleAreaProperty, value); }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        if (Bounds.IsEmpty || Zoom <= 0)
            return;

        // The parent canvas supplies the forward scale. Draw the pens in
        // viewport units so their thickness and dash lengths stay constant.
        drawingContext.PushTransform(new ScaleTransform(1 / Zoom, 1 / Zoom));
        if (ShowOriginLines && !VisibleArea.IsEmpty)
        {
            double x = (PathMargin - Bounds.X) * Zoom;
            double y = (PathMargin - Bounds.Y) * Zoom;
            drawingContext.DrawLine(OriginPen, new Point(VisibleArea.Left * Zoom, y), new Point(VisibleArea.Right * Zoom, y));
            drawingContext.DrawLine(OriginPen, new Point(x, VisibleArea.Top * Zoom), new Point(x, VisibleArea.Bottom * Zoom));
        }

        if (ShowBoundingBox)
        {
            double margin = PathMargin * Zoom;
            var rectangle = new Rect(margin, margin, Bounds.Width * Zoom, Bounds.Height * Zoom);
            drawingContext.DrawRectangle(null, BoundsPen, rectangle);
            DrawCornerLabel(drawingContext, Bounds.TopLeft, rectangle.TopLeft, -1, -1);
            DrawCornerLabel(drawingContext, Bounds.TopRight, rectangle.TopRight, 1, -1);
            DrawCornerLabel(drawingContext, Bounds.BottomLeft, rectangle.BottomLeft, -1, 1);
            DrawCornerLabel(drawingContext, Bounds.BottomRight, rectangle.BottomRight, 1, 1);
        }
        drawingContext.Pop();
    }

    private void DrawCornerLabel(DrawingContext context, Point coordinates, Point corner, int horizontal, int vertical)
    {
        const double centerDistance = 24;
        double offset = centerDistance / Math.Sqrt(2);
        var text = new FormattedText($"({coordinates.X:0.##}, {coordinates.Y:0.##})",
            CultureInfo.CurrentCulture, FlowDirection.LeftToRight, LabelTypeface, 12,
            SystemColors.ControlTextBrush, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        var origin = new Point(
            corner.X + horizontal * offset - text.Width / 2,
            corner.Y + vertical * offset - text.Height / 2);
        context.DrawText(text, origin);
    }

    private static DependencyProperty Register<T>(string name, T defaultValue) =>
        DependencyProperty.Register(name, typeof(T), typeof(DrawingGuides),
            new FrameworkPropertyMetadata(defaultValue, FrameworkPropertyMetadataOptions.AffectsRender));

    private static Pen CreatePen(Color color)
    {
        var pen = new Pen(new SolidColorBrush(color), 1)
        {
            DashStyle = new DashStyle(new[] { 4.0, 4.0 }, 0),
            DashCap = PenLineCap.Flat,
        };
        pen.Freeze();
        return pen;
    }
}
