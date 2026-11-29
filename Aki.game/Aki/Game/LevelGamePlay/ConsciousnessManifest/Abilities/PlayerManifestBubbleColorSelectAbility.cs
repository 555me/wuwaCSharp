using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleColorSelectAbility : PlayerManifestAbilityBase
{
	public override bool NeedTickInternal => true;

	public PlayerManifestBubbleColorSelectAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorSelect, SelectColor);
		ConsciousnessManifestBubbleColorUtils.Instance.Refresh(entity, Component.Context);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		ConsciousnessManifestBubbleColorUtils.Instance.Refresh(entity, Component.Context);
	}

	private void SelectColor()
	{
		ConsciousnessManifestContext context = Component.Context;
		if (!context.IsActive)
		{
			return;
		}
		List<BPE_BubbleColor> list = NoLinq.OrderByToList<BPE_BubbleColor, int>(NoLinq.Distinct<BPE_BubbleColor>((IEnumerable<BPE_BubbleColor>)context.BubbleColorContributions.Values), (Func<BPE_BubbleColor, int>)((BPE_BubbleColor color) => (int)color));
		if (context.RestrictBubbleColorsToBarriers)
		{
			if (context != null && context.HasBubbleCoreTarget && !context.HasBubbleBarrierColors && list.Count > 0)
			{
				BPE_BubbleColor item = (list.Contains(context.BubbleColor) ? context.BubbleColor : list[0]);
				list.Clear();
				list.Add(item);
			}
			else if (NoLinq.Any<BPE_BubbleColor>((IEnumerable<BPE_BubbleColor>)list, (Func<BPE_BubbleColor, bool>)((BPE_BubbleColor color) => context.BubbleColorWeights.GetValueOrDefault(color, 0) > 0)))
			{
				list.RemoveAll((BPE_BubbleColor color) => context.BubbleColorWeights.GetValueOrDefault(color, 0) <= 0);
			}
		}
		context.UsableBubbleColors.Clear();
		context.UsableBubbleColors.AddRange(list);
		bool hasValue = context.ForcedBubbleColor.HasValue;
		bool flag = context != null && context.HasLoadedUniversalBubble && !context.BubbleReloadRequested;
		if (hasValue || context.BubbleReloadRequested || (!flag && !list.Contains(context.BubbleColor)))
		{
			context.HasLoadedUniversalBubble = false;
			BPE_BubbleColor? bPE_BubbleColor = context.ForcedBubbleColor ?? RandomColor(context);
			if (bPE_BubbleColor.HasValue)
			{
				BPE_BubbleColor valueOrDefault = bPE_BubbleColor.GetValueOrDefault();
				if (context.BubbleColor != valueOrDefault || context.BubbleReloadRequested)
				{
					context.CurrentBubbleShotPlan = null;
				}
				context.BubbleColor = valueOrDefault;
				context.HasLoadedUniversalBubble = hasValue;
				context.BubbleReloadRequested = false;
			}
			else
			{
				context.CurrentBubbleShotPlan = null;
			}
		}
		ConsciousnessManifestTagUtils.UpdateColor(((EntityComponent)Component).Entity, context);
	}

	private static BPE_BubbleColor? RandomColor(ConsciousnessManifestContext context)
	{
		List<BPE_BubbleColor> usableBubbleColors = context.UsableBubbleColors;
		if (usableBubbleColors.Count == 0)
		{
			return null;
		}
		Dictionary<BPE_BubbleColor, int> weights = context.BubbleColorWeights;
		int num = NoLinq.Sum<BPE_BubbleColor>((IEnumerable<BPE_BubbleColor>)usableBubbleColors, (Func<BPE_BubbleColor, int>)((BPE_BubbleColor color) => Math.Max(weights.GetValueOrDefault(color, 0), 0)));
		if (num <= 0)
		{
			int index = Math.Min(usableBubbleColors.Count - 1, (int)Math.Floor(MathUtils.Instance.GetRandomRange(0.0, (double)usableBubbleColors.Count)));
			return usableBubbleColors[index];
		}
		double randomRange = MathUtils.Instance.GetRandomRange(0.0, (double)num);
		int num2 = 0;
		foreach (BPE_BubbleColor item in usableBubbleColors)
		{
			num2 += Math.Max(weights.GetValueOrDefault(item, 0), 0);
			if (randomRange < (double)num2)
			{
				return item;
			}
		}
		return usableBubbleColors[usableBubbleColors.Count - 1];
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorSelect, SelectColor);
		ConsciousnessManifestContext context = Component.Context;
		context.UsableBubbleColors.Clear();
		context.HasLoadedUniversalBubble = false;
		context.BubbleReloadRequested = true;
		context.ColorStateTag.Clear();
	}
}
