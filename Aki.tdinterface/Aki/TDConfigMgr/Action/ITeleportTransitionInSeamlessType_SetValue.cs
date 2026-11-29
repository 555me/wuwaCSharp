using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionInSeamlessType_SetValue
{
	public ETeleportTransitionType Type;

	public string EffectDaPath;

	public float LeastTime;

	public float EffectExpandTime;

	public float EffectCollapseTime;

	public string? SceneEffectDaPath;

	public string? TransitionWeatherDaPath;

	public IFloorSettings? FloorSettings;

	public bool? IsTeleportInPlace;

	public List<EKeepMovementState>? KeepMovementStates;

	public ISeamlessTeleportFinishConfig? SeamlessTeleportFinishConfig;

	public bool? IsNormalStreamingLoad;
}
