using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestTagUtils
{
	public static void UpdateColor(Entity owner, ConsciousnessManifestContext context)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		int tagId = 0;
		FGameplayTag val = default;
		if (context != null && context.IsActive && context.ActiveProfile is PDA_ConsciousnessManifestBubbleProfile_C pDA_ConsciousnessManifestBubbleProfile_C && ConsciousnessManifestBubbleShotUtils.IsCurrentColorUsable(context) && pDA_ConsciousnessManifestBubbleProfile_C.BubbleColorTags.TryGetValue(TEnumAsByte<BPE_BubbleColor>.op_Implicit(context.BubbleColor), ref val))
		{
			tagId = GameplayTagExtensions.TagId(val);
		}
		context.ColorStateTag.Set(owner, tagId);
	}

	public static void UpdateAim(Entity owner, ConsciousnessManifestContext context)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int tagId = 0;
		if (context.IsActive && context != null && context.ActiveProfile is PDA_ConsciousnessManifestFishProfile_C pDA_ConsciousnessManifestFishProfile_C)
		{
			ConsciousnessAimResult aimResult = context.AimResult;
			if (aimResult != null && aimResult.IsValidGameplayTarget)
			{
				tagId = GameplayTagExtensions.TagId(pDA_ConsciousnessManifestFishProfile_C.AimTargetTag);
			}
		}
		context.AimStateTag.Set(owner, tagId);
	}
}
