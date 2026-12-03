using System.Linq;
using System.Threading;
using System.Windows;
using NUnit.Framework;
using PathViewer.PathCommands;

namespace PathViewer.Tests;

[TestFixture, Apartment(ApartmentState.STA), SetCulture("en-US")]
public class EditorTests
{
    [TestCase("M0,0 L20,0 l0,10", 2, 20, 0, 0, 10)]
    [TestCase("M0,0 L20,0 l0,10 Z", 3, 0, 0, 20, 10)]
    [TestCase("M0,0 L20,0 M40,40 L50,55", 3, 40, 40, 10, 15)]
    [TestCase("M0,0 L20,0 M40,40", 2, 37, 37, 6, 6)]
    public void SelectionHighlightsOnlyItsGeometry(string data, int index, double x, double y, double width, double height)
    {
        using var editor = new PathViewModel { Data = data, SelectedIndex = index };
        Assert.That(editor.SelectedGeometry?.Bounds, Is.EqualTo(new Rect(x, y, width, height)));
        editor.DeselectCommand.Execute(null);
        Assert.That(editor.SelectedIndex, Is.EqualTo(-1));
        Assert.That(editor.SelectedGeometry, Is.Null);
    }

    [TestCase(1)]
    [TestCase(2)]
    public void PointerUsesCanvasUnitsAndClearsOnLeave(double zoom)
    {
        using var editor = new PathViewModel { Data = "M-10,-5 L30,20", Zoom = zoom };
        editor.UpdateMouseCoordinates(new Point(editor.PathMargin, editor.PathMargin));
        Assert.That(editor.MouseCoordinatesText, Is.EqualTo("X: -10, Y: -5"));
        editor.UpdateMouseCoordinates(new Point(editor.PathStartX, editor.PathStartY));
        Assert.That(editor.MouseCoordinatesText, Is.EqualTo("X: 0, Y: 0"));
        editor.UpdateMouseCoordinates(null);
        Assert.That(editor.MouseCoordinatesText, Is.EqualTo("X: N/A, Y: N/A"));
    }

    [TestCase("M1,2")]
    [TestCase("l3,4")]
    [TestCase("H5")]
    [TestCase("v6")]
    [TestCase("C1,2,3,4,5,6", Category = "KnownIssue")]
    [TestCase("s1,2,3,4")]
    [TestCase("Q1,2,3,4")]
    [TestCase("t3,4")]
    [TestCase("A5,6,30,1,0,8,9")]
    [TestCase("z")]
    public void EditingExplicitCommandPreservesParameters(string text)
    {
        using var editor = new AddOrEditViewModel(PathCommand.Parse(text));
        Assert.That(editor.Result, Is.EqualTo(text));
    }

    [Test]
    public void CorrectingInvalidTextRestoresBoundsAndClearsError()
    {
        using var editor = new PathViewModel { Data = "M0,0 L" };
        Assert.That(editor.PathError, Is.Not.Null);
        editor.Data = "M-2,3 L8,7";
        Assert.That(editor.PathError, Is.Null);
        Assert.That(editor.Bounds, Is.EqualTo(new Rect(-2, 3, 10, 4)));
        Assert.That(editor.PathCommands, Has.Count.EqualTo(2));
    }

    [Test]
    public void ReorderingAndDeletingRegenerateText()
    {
        using var editor = new PathViewModel { Data = "M0,0 L1,2 L3,4" };
        editor.SelectedIndex = 2;
        editor.SelectedItem = editor.PathCommands[2];
        editor.MoveUpCommand.Execute(null);
        Assert.That(editor.Data, Is.EqualTo("M0,0 L3,4 L1,2"));
        editor.SelectedIndex = 1;
        editor.SelectedItem = editor.PathCommands[1];
        editor.DeleteCommand.Execute(null);
        Assert.That(editor.Data, Is.EqualTo("M0,0 L1,2"));
        editor.ClearCommand.Execute(null);
        Assert.That(editor.PathCommands, Is.Empty);
        Assert.That(editor.Data, Is.Empty);
    }

    [Test]
    public void AspectLockCouplesDimensionsUntilUnlocked()
    {
        using var dialog = new ScaleOrMoveViewModel(20, 10, true);
        dialog.Width = 40;
        Assert.That(dialog.Height, Is.EqualTo(20));
        dialog.IsAspectLocked = false;
        dialog.Height = 5;
        Assert.That(dialog.Width, Is.EqualTo(40));
    }

    [Test, Category("KnownIssue")]
    public void EditingPreservesImplicitLineEndpoint()
    {
        using var editor = new PathViewModel { Data = "M0,0 L10,10 20,0 Z" };
        Assert.That(editor.Bounds.Right, Is.EqualTo(20));
        editor.SelectedIndex = editor.PathCommands.Count - 1;
        editor.SelectedItem = editor.PathCommands.Last();
        editor.DeleteCommand.Execute(null);
        Assert.That(editor.Bounds.Right, Is.EqualTo(20));
    }

    [Test, Category("KnownIssue")]
    public void TranslatingRelativeLinePreservesItsVector()
    {
        var line = Line.Parse("l5,0");
        line.MovePath(10, 0);
        Assert.That(line.EndX, Is.EqualTo(5));
    }

    [Test, Category("KnownIssue"), SetCulture("es-ES")]
    public void DecimalCoordinatesUseInvariantSyntax()
    {
        var line = Line.Parse("L1.5,2.5");
        Assert.Multiple(() =>
        {
            Assert.That(line.EndX, Is.EqualTo(1.5));
            Assert.That(new Line { IsAbsolute = true, EndX = 1.5, EndY = 2.5 }.ToString(),
                Is.EqualTo("L1.5,2.5"));
        });
    }

    [TestCase(0, 10), TestCase(10, 0), Category("KnownIssue")]
    public void ResizingDegenerateBoundsKeepsDimensionsFinite(double width, double height)
    {
        using var dialog = new ScaleOrMoveViewModel(width, height, true);
        if (width == 0) dialog.Width = 5;
        else dialog.Height = 5;
        Assert.That(double.IsFinite(dialog.Width) && double.IsFinite(dialog.Height), Is.True);
    }
}
