using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MovieMode;

public class MovieModeAspectViewParams : IMovieModeAspectViewParams
{
	public required bool IsBanAdaptation { get; set; }

	public required ELayerType[]? AdaptUiLayers { get; set; }

	public required bool? IsIgnoreUiLayerVisible { get; set; }
}
