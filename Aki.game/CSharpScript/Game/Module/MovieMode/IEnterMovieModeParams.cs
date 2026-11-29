using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MovieMode;

public interface IEnterMovieModeParams
{
	float BlendTime { get; set; }

	IMovieCameraConfig? MovieCameraConfig { get; set; }

	EntityHandle? FollowTarget { get; set; }

	float? DelayDuration { get; set; }

	bool? IsEnableEsc { get; set; }

	bool? IsEnablePhoto { get; set; }

	bool? IsAutoExitInFlowSequence { get; set; }

	bool? IsBanAdaptation { get; set; }

	UiPanelBase? Parent { get; set; }

	ELayerType? UiLayer { get; set; }

	ELayerType[]? AdaptUiLayers { get; set; }

	bool? IsIgnoreUiLayerVisible { get; set; }

	bool? IsNeedMovieModeUi { get; set; }
}
