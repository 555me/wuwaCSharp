using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MovieMode;

public class EnterMovieModeParams : IEnterMovieModeParams
{
	public required float BlendTime { get; set; }

	public IMovieCameraConfig? MovieCameraConfig { get; set; }

	public EntityHandle? FollowTarget { get; set; }

	public float? DelayDuration { get; set; }

	public bool? IsEnableEsc { get; set; }

	public bool? IsEnablePhoto { get; set; }

	public bool? IsAutoExitInFlowSequence { get; set; }

	public bool? IsBanAdaptation { get; set; }

	public UiPanelBase? Parent { get; set; }

	public ELayerType? UiLayer { get; set; }

	public ELayerType[]? AdaptUiLayers { get; set; }

	public bool? IsIgnoreUiLayerVisible { get; set; }

	public bool? IsNeedMovieModeUi { get; set; }
}
