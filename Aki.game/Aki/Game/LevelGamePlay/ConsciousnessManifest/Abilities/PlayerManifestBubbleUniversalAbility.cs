using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleUniversalAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly List<ELevelEntityAbilityType> _blockedTypes = new List<ELevelEntityAbilityType>();

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		ConsciousnessManifestContext consciousnessManifestContext = Component?.Context;
		if (consciousnessManifestContext != null && consciousnessManifestContext.IsActive && consciousnessManifestContext.ActiveProfile is PDA_ConsciousnessManifestBubbleEnergyProfile_C)
		{
			BPE_BubbleColor? universalBubbleColor = consciousnessManifestContext.UniversalBubbleColor;
			if (universalBubbleColor.HasValue)
			{
				return consciousnessManifestContext.UniversalBubbleRemainingMilliseconds > 0f;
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
		ConsciousnessManifestContext context = Component.Context;
		BPE_BubbleColor value = context.UniversalBubbleColor.Value;
		context.BubbleColorContributions[Type] = value;
		context.ForcedBubbleColor = value;
		context.BubbleReloadRequested = true;
		(ELevelEntityAbilityType, BPE_BubbleColor)[] unlockAbilities = ConsciousnessManifestBubbleColorUtils.Instance.UnlockAbilities;
		for (int i = 0; i < unlockAbilities.Length; i++)
		{
			(ELevelEntityAbilityType, BPE_BubbleColor) tuple = unlockAbilities[i];
			if (tuple.Item2 != value)
			{
				Block(tuple.Item1);
			}
		}
		Block(ELevelEntityAbilityType.PlayerManifestBubbleColorWeight);
	}

	private void Block(ELevelEntityAbilityType type)
	{
		_blockedTypes.Add(type);
		Component.AbilityContainer.BlockAbility(type, ELevelEntityAbilityBlockKey.ManifestUniversalBubble);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestContext context = Component.Context;
		context.UniversalBubbleRemainingMilliseconds = Math.Max(0f, context.UniversalBubbleRemainingMilliseconds - Math.Max(deltaMilliseconds, 0f));
		if (context.UniversalBubbleRemainingMilliseconds <= 0f)
		{
			ConsciousnessManifestBubbleColorUtils.Instance.Refresh(entity, context);
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		ConsciousnessManifestContext context = Component.Context;
		context.BubbleColorContributions.Remove(Type);
		context.ForcedBubbleColor = null;
		context.UniversalBubbleRemainingMilliseconds = 0f;
		foreach (ELevelEntityAbilityType blockedType in _blockedTypes)
		{
			Component.AbilityContainer.UnblockAbility(blockedType, ELevelEntityAbilityBlockKey.ManifestUniversalBubble);
		}
		_blockedTypes.Clear();
	}
}
