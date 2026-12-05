using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionInSeamlessTypeT
{
	public ETeleportTransitionType Type { get; set; }

	public string EffectDaPath { get; set; }

	public float LeastTime { get; set; }

	public float EffectExpandTime { get; set; }

	public float EffectCollapseTime { get; set; }

	public string SceneEffectDaPath { get; set; }

	public string TransitionWeatherDaPath { get; set; }

	public IFloorSettingsT FloorSettings { get; set; }

	public bool IsTeleportInPlace { get; set; }

	public List<EKeepMovementState> KeepMovementStates { get; set; }

	public ISeamlessTeleportFinishConfigT SeamlessTeleportFinishConfig { get; set; }

	public bool IsNormalStreamingLoad { get; set; }

	public byte NullMask { get; set; }

	public ITeleportTransitionInSeamlessTypeT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		EffectDaPath = null;
		LeastTime = 0f;
		EffectExpandTime = 0f;
		EffectCollapseTime = 0f;
		SceneEffectDaPath = null;
		TransitionWeatherDaPath = null;
		FloorSettings = null;
		IsTeleportInPlace = false;
		KeepMovementStates = null;
		SeamlessTeleportFinishConfig = null;
		IsNormalStreamingLoad = false;
		NullMask = 0;
	}
}
