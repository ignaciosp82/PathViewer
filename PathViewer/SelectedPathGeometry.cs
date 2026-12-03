using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace PathViewer;

internal static class SelectedPathGeometry
{
    public static Geometry? Create(string prefix, string previousPrefix, bool isMove)
    {
        var current = PathGeometry.CreateFromGeometry(Geometry.Parse(prefix)).Figures.LastOrDefault();
        if (current is null)
            return null;

        if (isMove)
            return new EllipseGeometry(current.StartPoint, 3, 3);

        if (current.IsClosed)
        {
            Point end = current.Segments.Count == 0 ? current.StartPoint : EndPoint(current.Segments.Last());
            return new LineGeometry(end, current.StartPoint);
        }

        var previous = PathGeometry.CreateFromGeometry(Geometry.Parse(previousPrefix)).Figures.LastOrDefault();
        int skip = previous is null || previous.IsClosed
            ? 0
            : previous.Segments.Sum(SegmentCount);
        var figure = new PathFigure { StartPoint = current.StartPoint, IsFilled = false };
        foreach (PathSegment segment in current.Segments)
        {
            int count = SegmentCount(segment);
            if (skip >= count)
            {
                figure.StartPoint = EndPoint(segment);
                skip -= count;
                continue;
            }

            figure.Segments.Add(skip == 0 ? segment.Clone() : Trim(segment, skip, figure));
            skip = 0;
        }

        return new PathGeometry(new[] { figure });
    }

    private static int SegmentCount(PathSegment segment) => segment switch
    {
        PolyLineSegment line => line.Points.Count,
        PolyBezierSegment cubic => cubic.Points.Count / 3,
        PolyQuadraticBezierSegment quadratic => quadratic.Points.Count / 2,
        _ => 1,
    };

    private static Point EndPoint(PathSegment segment) => segment switch
    {
        LineSegment line => line.Point,
        ArcSegment arc => arc.Point,
        BezierSegment cubic => cubic.Point3,
        QuadraticBezierSegment quadratic => quadratic.Point2,
        PolyLineSegment line => line.Points.Last(),
        PolyBezierSegment cubic => cubic.Points.Last(),
        PolyQuadraticBezierSegment quadratic => quadratic.Points.Last(),
        _ => throw new System.NotSupportedException(),
    };

    private static PathSegment Trim(PathSegment segment, int skip, PathFigure figure)
    {
        var (points, stride) = segment switch
        {
            PolyLineSegment line => (line.Points, 1),
            PolyBezierSegment cubic => (cubic.Points, 3),
            PolyQuadraticBezierSegment quadratic => (quadratic.Points, 2),
            _ => throw new System.NotSupportedException(),
        };
        int first = skip * stride;
        figure.StartPoint = points[first - 1];
        var remaining = points.Skip(first);
        return stride switch
        {
            1 => new PolyLineSegment(remaining, true),
            2 => new PolyQuadraticBezierSegment(remaining, true),
            _ => new PolyBezierSegment(remaining, true),
        };
    }
}
