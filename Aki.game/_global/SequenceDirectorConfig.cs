using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using UnrealEngine;

public class SequenceDirectorConfig
{
	public SSceneInteractionSequence UeConfig;

	public bool IsLoopOverride;

	public float PlayRateOverride;

	public bool ReverseOverride;

	public bool IsLoop => IsLoopOverride;

	public float PlayRate => PlayRateOverride;

	public bool Reverse => ReverseOverride;

	public ULevelSequence? Sequence => UeConfig.Sequence;

	public SequenceDirectorConfig(SSceneInteractionSequence ueConfig, bool isLoopOverride = false, float playRateOverride = 0f, bool reverseOverride = false)
	{
		UeConfig = ueConfig;
		IsLoopOverride = ((!isLoopOverride) ? ueConfig.IsLoop : isLoopOverride);
		PlayRateOverride = ((playRateOverride == 0f) ? ueConfig.PlayRate : playRateOverride);
		ReverseOverride = ((!reverseOverride) ? ueConfig.Reverse : reverseOverride);
	}
}
