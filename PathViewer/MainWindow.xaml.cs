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
    }

    private void OverlayCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (DrawingCanvas.IsMouseCaptured)
        {
            Vector displacement = e.GetPosition(DrawingViewport) - _dragStart;
            DrawingViewport.ScrollToHorizontalOffset(_dragOffset.X - displacement.X);
            DrawingViewport.ScrollToVerticalOffset(_dragOffset.Y - displacement.Y);
        }

        if (DataContext is PathViewModel viewModel)
        {
            viewModel.UpdateMouseCoordinates(e.GetPosition(DrawingCanvas));
        }
    }

    private void DrawingViewport_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!DrawingCanvas.IsMouseOver || DataContext is not PathViewModel viewModel)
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
        viewModel.Zoom = zoom;
        DrawingViewport.ScrollToHorizontalOffset(DrawingViewport.HorizontalOffset + anchor.X * (zoom - previousZoom));
        DrawingViewport.ScrollToVerticalOffset(DrawingViewport.VerticalOffset + anchor.Y * (zoom - previousZoom));
    }

    private void DrawingCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(DrawingViewport);
        _dragOffset = new Point(DrawingViewport.HorizontalOffset, DrawingViewport.VerticalOffset);
        if (DrawingCanvas.CaptureMouse())
        {
            DrawingCanvas.Cursor = Cursors.ScrollAll;
            e.Handled = true;
        }
    }

    private void DrawingCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (DrawingCanvas.IsMouseCaptured)
        {
            DrawingCanvas.ReleaseMouseCapture();
            e.Handled = true;
        }
    }

    private void DrawingCanvas_LostMouseCapture(object sender, MouseEventArgs e)
    {
        DrawingCanvas.ClearValue(CursorProperty);
    }

    private void OverlayCanvas_MouseLeave(object sender, MouseEventArgs e)
    {
        if (DataContext is PathViewModel viewModel)
        {
            viewModel.UpdateMouseCoordinates(null);
        }
    }
}
