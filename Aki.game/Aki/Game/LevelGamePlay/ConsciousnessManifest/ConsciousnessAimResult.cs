using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessAimResult
{
	public bool HasAimPoint;

	public bool IsValidGameplayTarget;

	public FVectorDouble AimPoint;

	public int TargetEntityId;

	public EConsciousnessManifestMode Mode;

	public BPE_BubbleColor? BubbleColor;

	public void Reset(EConsciousnessManifestMode mode)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		HasAimPoint = false;
		IsValidGameplayTarget = false;
		AimPoint = default;
		TargetEntityId = 0;
		Mode = mode;
		BubbleColor = null;
	}
}
