# PathViewer roadmap

## Correctness fixes

| Priority | Proposed change | Acceptance criteria |
| --- | --- | --- |
| 1. Preserve the full path | In `PathViewModel.ParseData`, consume the full expression, expand implicit parameter groups, and publish the new command list only after validation. Disable actions that would rewrite **Data** while it contains an error. Fix `CubicBezier.Parse` to read six parameters and use the correct endpoint groups. | Removing the close command from `M0,0 L10,10 20,0 Z` keeps the right bound at 20. All six values in `C1,2,3,4,5,6` survive editing. Cover extra coordinate pairs after `M`, exponent notation, and invalid input partway through an expression. |
| 2. Translate without changing the shape | Translate absolute positions and the initial relative move. Preserve subsequent relative vectors, including control points and arc endpoints. | Translating `M10,10 l5,0` by (10, 0) produces `M20,10 l5,0`. Test closed subfigures and mixed absolute and relative commands. Compare start points, endpoints, and bounds. |
| 3. Resize paths with a zero dimension | Keep a zero-size axis fixed and allow resizing the other axis. Disable resizing for empty geometry and validate dimensions and scale factors before modifying commands. | A vertical line can double in height and a horizontal line can double in width. Dimensions stay finite. Cover points and empty paths as well. |
| 4. Use invariant numeric syntax | Parse and serialize numbers using invariant culture in every command. WPF startup already sets invariant culture on the UI thread, but the model can also run under a different culture. | `L1.5,2.5` retains its values and spelling under both `es-ES` and `en-US`. Cover negative values and scientific notation. |

Run each reproduction before applying its fix. Once the case passes, remove its `KnownIssue` category and run the passing suite. The zero-dimension regression currently covers the resize dialog. Extend it to cover the transformation of the full path.

## Future improvements

1. **Undo and redo.** Record each confirmed edit, move, resize, or clear operation and restore both the path expression and the selected command.
2. **Locate parsing errors.** Highlight the first unrecognized token in **Data** and indicate the expected parameter.
3. **Copy as XAML.** Generate a reusable `Path` element with `Data`, `Stroke`, `StrokeThickness`, and `Fill`.
