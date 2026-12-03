using System;
using System.Windows;
using System.Windows.Input;

namespace PathViewer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private Point _dragStart;
    private Point _dragOffset;

    public MainWindow()
    {
        InitializeComponent();
        DrawingViewport.LayoutUpdated += (_, _) => UpdateGuideViewport();
        DrawingPan.Changed += (_, _) => UpdateGuideViewport();
    }

    private void UpdateGuideViewport()
    {
        if (!DrawingCanvas.IsVisible || DrawingViewport.ViewportWidth <= 0 || DrawingViewport.ViewportHeight <= 0)
            return;

        Point topLeft = DrawingViewport.TranslatePoint(new Point(), DrawingCanvas);
        Point bottomRight = DrawingViewport.TranslatePoint(
            new Point(DrawingViewport.ViewportWidth, DrawingViewport.ViewportHeight), DrawingCanvas);
        var visibleArea = new Rect(topLeft, bottomRight);
        if (CanvasGuides.VisibleArea != visibleArea)
            CanvasGuides.VisibleArea = visibleArea;
    }

    private void OverlayCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (DrawingSurface.IsMouseCaptured)
        {
            Vector displacement = e.GetPosition(DrawingViewport) - _dragStart;
            DrawingPan.X = _dragOffset.X + displacement.X;
            DrawingPan.Y = _dragOffset.Y + displacement.Y;
        }

        if (DataContext is PathViewModel viewModel)
        {
            viewModel.UpdateMouseCoordinates(e.GetPosition(DrawingCanvas));
        }
    }

    private void DrawingViewport_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!DrawingSurface.IsMouseOver || !DrawingCanvas.IsVisible || DataContext is not PathViewModel viewModel)
        {
            return;
        }

        double previousZoom = viewModel.Zoom;
        double zoom = Math.Clamp(previousZoom * Math.Pow(1.2, e.Delta / 120.0), 0.01, 8.0);
        e.Handled = true;
        if (zoom == previousZoom)
        {
            return;
        }

        Point anchor = e.GetPosition(DrawingCanvas);
        Point pointer = e.GetPosition(DrawingViewport);
        viewModel.Zoom = zoom;
        DrawingViewport.UpdateLayout();
        Vector correction = pointer - DrawingCanvas.TranslatePoint(anchor, DrawingViewport);
        DrawingPan.X += correction.X;
        DrawingPan.Y += correction.Y;
    }

    private void DrawingSurface_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!DrawingCanvas.IsVisible)
            return;

        _dragStart = e.GetPosition(DrawingViewport);
        _dragOffset = new Point(DrawingPan.X, DrawingPan.Y);
        if (DrawingSurface.CaptureMouse())
        {
            DrawingSurface.Cursor = Cursors.ScrollAll;
            e.Handled = true;
        }
    }

    private void DrawingSurface_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (DrawingSurface.IsMouseCaptured)
        {
            DrawingSurface.ReleaseMouseCapture();
            e.Handled = true;
        }
    }

    private void DrawingSurface_LostMouseCapture(object sender, MouseEventArgs e)
    {
        DrawingSurface.ClearValue(CursorProperty);
    }

    private void OverlayCanvas_MouseLeave(object sender, MouseEventArgs e)
    {
        if (DataContext is PathViewModel viewModel)
        {
            viewModel.UpdateMouseCoordinates(null);
        }
    }
}
