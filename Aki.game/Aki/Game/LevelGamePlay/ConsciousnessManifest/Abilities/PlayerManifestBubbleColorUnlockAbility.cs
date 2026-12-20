using System;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleColorUnlockAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate, BPE_BubbleColor color) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	public override bool ShouldActivate(Entity entity)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		ConsciousnessManifestContext consciousnessManifestContext = Component?.Context;
		if (consciousnessManifestContext != null && consciousnessManifestContext.IsActive)
		{
			BPE_BubbleColor? universalBubbleColor = consciousnessManifestContext.UniversalBubbleColor;
			if (universalBubbleColor.HasValue)
			{
				BPE_BubbleColor? blockBubbleColor = consciousnessManifestContext.BlockBubbleColor;
				if (blockBubbleColor.HasValue && consciousnessManifestContext.ActiveProfile is PDA_ConsciousnessManifestBubbleProfile_C pDA_ConsciousnessManifestBubbleProfile_C && color != consciousnessManifestContext.BlockBubbleColor)
				{
					if (pDA_ConsciousnessManifestBubbleProfile_C.BubbleColorUnlockRules.Num() == 0)
					{
						if (consciousnessManifestContext.Mode == EConsciousnessManifestMode.BubbleEnergy)
						{
							return color != consciousnessManifestContext.UniversalBubbleColor;
						}
						return true;
					}
					BaseTagComponent component = entity.GetComponent<BaseTagComponent>();
					Enumerator<ST_ConsciousnessManifestBubbleColorRule> enumerator = pDA_ConsciousnessManifestBubbleProfile_C.BubbleColorUnlockRules.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							ST_ConsciousnessManifestBubbleColorRule current = enumerator.Current;
							int num = GameplayTagExtensions.TagId(current.RequiredTag);
							if (num == 0 || component == null || !component.HasExactTag(num))
							{
								continue;
							}
							Enumerator<TEnumAsByte<BPE_BubbleColor>> enumerator2 = current.Colors.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									if (TEnumAsByte<BPE_BubbleColor>.op_Implicit(enumerator2.Current) == color)
									{
										return true;
									}
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
					return false;
				}
			}
		}
		return false;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !ShouldActivate(entity);
	}

	public override void OnActivated(Entity entity)
	{
		Component.Context.BubbleColorContributions[Type] = color;
	}

	public override void OnDeactivated(Entity entity)
	{
		Component.Context.BubbleColorContributions.Remove(Type);
	}
}
