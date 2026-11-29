using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using UnrealEngine;

public class SkeletalMontageConfig
{
	public SSceneInteractionMontage UeConfig;

	public int PendingFrameCount;

	public bool PendingCompHiddenInGame;

	public EVisibilityBasedAnimTickOption PendingCompVisibilityBasedAnimTickOption;

	public SkeletalMontageConfig(SSceneInteractionMontage ueConfig, int pendingFrameCount = 0, bool pendingCompHiddenInGame = false, EVisibilityBasedAnimTickOption pendingCompVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UeConfig = ueConfig;
		PendingFrameCount = pendingFrameCount;
		PendingCompHiddenInGame = pendingCompHiddenInGame;
		PendingCompVisibilityBasedAnimTickOption = pendingCompVisibilityBasedAnimTickOption;
	}

	public bool IsPendingApplyProps()
	{
		return PendingFrameCount > 0;
	}
}
