using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MovieMode;

public interface IMovieModeAspectViewParams
{
	bool IsBanAdaptation { get; set; }

	ELayerType[]? AdaptUiLayers { get; set; }

	bool? IsIgnoreUiLayerVisible { get; set; }
}
