# PathViewer

PathViewer is a Windows desktop app for previewing and editing WPF `Path.Data` expressions. Paste a path from XAML to inspect its geometry, adjust individual commands, and copy the edited expression back into your project.

![PathViewer showing a path preview and its command list](docs/pathviewer.png)

## Quick start

Build and run on Windows with Git and the .NET 9 SDK installed. The WPF project targets Windows SDK version 10.0.22621.0.

```powershell
git clone https://github.com/ignaciosp82/PathViewer.git
cd PathViewer
dotnet run --project PathViewer/PathViewer.csproj
```

Paste the following into **Data** to draw a triangle. The preview updates as you type.

```text
M0,0 L40,0 L40,30 Z
```

Double-click the second command and change its endpoint to `60,0`. After you confirm, **Data** shows the updated expression and **Path Size** reports a width of 60 and a height of 30.

## Editing and inspecting paths

| Task | How to do it |
| --- | --- |
| Add or insert a command | Append a command or insert one before the selected row. |
| Locate a command | Select its row in **Path Commands** to dim the rest of the drawing. A move command marks the figure's start point. Use **Deselect** or press **Esc** to restore the full drawing. |
| Edit a command | Double-click a row or use **Edit**. Choose the command type, enter its parameters, and review the expression in the dialog. Confirm with **OK** or cancel with **Esc**. |
| Reorder or remove commands | Use the arrow buttons to move the selected row. Delete the selection or clear the entire path. Row actions are also available from the context menu. |
| Move the path | Enter X and Y offsets. The default offsets move the top-left corner of the bounds to the origin. See the roadmap for the current limitation with relative commands. |
| Resize the path | Enter the target width or height. The aspect-ratio lock is on by default. Unlock it to resize each axis independently. Scaling uses the coordinate origin. |
| Change the preview | Choose stroke and fill colors and a stroke thickness from 1 to 20. These settings apply to the preview. |
| Inspect the geometry | Toggle **Show Origin Lines** or **Show Bounding Box**. The status bar reports size, top-left origin, bottom-right extent, and pointer coordinates in path units. |
| Zoom and pan | Use the mouse wheel over the canvas to zoom toward the pointer, or set the zoom between 1% and 800% with the slider. Drag the canvas with the left mouse button to pan. Use the reset button to return to 100%. |

The **Data** field accepts multiple lines. If parsing fails, the error appears below the editor. Correct the expression to restore the preview. Copy the contents of **Data** when you're ready to reuse the geometry.

### Command reference

Uppercase commands use absolute coordinates. Lowercase commands use offsets from the current point. In the command dialog, use **Absolute Position** to switch between them.

| Command | Parameters | Operation |
| --- | --- | --- |
| `M` / `m` | x, y | Start a figure. |
| `L` / `l` | x, y | Draw a straight line. |
| `H` / `h` | x | Draw a horizontal line. |
| `V` / `v` | y | Draw a vertical line. |
| `C` / `c` | x1, y1, x2, y2, x, y | Draw a cubic Bézier curve with two control points. |
| `S` / `s` | x2, y2, x, y | Draw a smooth cubic Bézier curve with an implicit first control point. |
| `Q` / `q` | x1, y1, x, y | Draw a quadratic Bézier curve with one control point. |
| `T` / `t` | x, y | Draw a smooth quadratic Bézier curve with an implicit control point. |
| `A` / `a` | rx, ry, rotation, large-arc flag, sweep flag, x, y | Draw an elliptical arc. Rotation is in degrees. Each flag is 0 or 1. |
| `Z` / `z` | — | Close the figure at its starting point. |

> [!IMPORTANT]
> Use a command letter for each segment before editing paths with repeated coordinate groups. For example, write `M0,0 L10,10 L20,0`. The current editor can drop implicit segments when it rewrites **Data**. See the [roadmap](PLAN.md) for other known limitations, including cubic Bézier parsing.

## Development

The WPF application lives in [PathViewer](PathViewer/), and the NUnit suite lives in [PathViewer.Tests](PathViewer.Tests/). Run these commands on Windows from the repository root.

```powershell
dotnet build PathViewer.sln
dotnet test PathViewer.sln --filter "TestCategory!=KnownIssue"
```

CI runs the passing suite in Debug and Release. To reproduce open defects, run `dotnet test PathViewer.sln --filter "TestCategory=KnownIssue"`. Running the solution tests without a filter includes those expected failures.

For a manual UI check, load the triangle above, toggle the guides and fill, zoom to 200% and reset, then cancel an edit with **Esc** and check that the expression is intact.

## Contributing

Report bugs through [GitHub Issues](https://github.com/ignaciosp82/PathViewer/issues). Include the path expression, the steps to reproduce the issue, and the expected and actual results. See the [roadmap](PLAN.md) for proposed fixes and their acceptance criteria.

## License

PathViewer is licensed under the [MIT License](LICENSE).
