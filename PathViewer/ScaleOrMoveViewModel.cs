using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PathViewer;

public partial class ScaleOrMoveViewModel : ViewModelBase
{
    // Design mode requires an empty contructor.
    public ScaleOrMoveViewModel() : this(100, 100, false) { }

    public ScaleOrMoveViewModel(
        double width,
        double height,
        bool isScaleMode)
    {
        IsScaleMode = isScaleMode;
        _updating = true;
        Width = width;
        Height = height;
        _updating = false;
    }

    private bool _updating;

    [ObservableProperty]
    private bool _isScaleMode;

    private double _width;
    public double Width
    {
        get => _width;
        set
        {
            double from = _width;
            if (SetProperty(ref _width, value)
                && IsScaleMode
                && IsAspectLocked
                && !_updating)
            {
                _updating = true;
                double scale = _width / from;
                Height *= scale;
                _updating = false;
            }
        }
    }

    private double _height;
    public double Height
    {
        get => _height;
        set
        {
            double from = _height;
            if (SetProperty(ref _height, value)
                && IsScaleMode
                && IsAspectLocked
                && !_updating)
            {
                _updating = true;
                double scale = _height / from;
                Width *= scale;
                _updating = false;
            }
        }
    }


    [ObservableProperty]
    private bool _isAspectLocked = true;

    public string WidthLabel =>
        IsScaleMode
        ? "Width"
        : "Offset X";

    public string HeightLabel =>
        IsScaleMode
        ? "Height"
        : "Offset Y";

    public string ActionLabel => IsScaleMode ? "Resize" : "Move";

    [ObservableProperty]
    private string? _validationMessage;

    [RelayCommand]
    public void Ok()
    {
        if (IsScaleMode && (!double.IsFinite(Width) || !double.IsFinite(Height) || Width <= 0 || Height <= 0))
        {
            ValidationMessage = "Width and height must be finite and greater than zero.";
            return;
        }
        OnClose();
    }
}
