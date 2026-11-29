using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.BubbleBarrier;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest.Abilities;

internal sealed class PlayerManifestBubbleColorWeightAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : PlayerManifestAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private readonly List<BPE_BubbleColor> _colors = new List<BPE_BubbleColor>();

	private readonly Dictionary<BPE_BubbleColor, int> _barrierWeights = new Dictionary<BPE_BubbleColor, int>();

	private readonly Dictionary<BPE_BubbleColor, int> _predictedWeights = new Dictionary<BPE_BubbleColor, int>();

	private BubbleShotPlan? _predictedPlan;

	private bool _hasPrediction;

	public override bool ShouldActivate(Entity entity)
	{
		return Component?.Context.IsActive ?? false;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return !ShouldActivate(entity);
	}

	public override void OnActivated(Entity entity)
	{
		EventSystem.Instance.AddWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorWeight, RefreshWeights);
		RefreshWeights();
	}

	private void RefreshWeights()
	{
		ConsciousnessManifestContext context = Component.Context;
		context.BubbleColorWeights.Clear();
		context.RestrictBubbleColorsToBarriers = context.Mode == EConsciousnessManifestMode.Bubble;
		context.HasBubbleCoreTarget = false;
		context.HasBubbleBarrierColors = false;
		if (!context.IsActive)
		{
			return;
		}
		PDA_ConsciousnessManifestProfile_C activeProfile = context.ActiveProfile;
		PDA_ConsciousnessManifestBubbleProfile_C profile = activeProfile as PDA_ConsciousnessManifestBubbleProfile_C;
		if (profile == null || !context.UniversalBubbleColor.HasValue || !context.BlockBubbleColor.HasValue)
		{
			return;
		}
		_colors.Clear();
		if (context.PendingBubbleShots.Count == 0)
		{
			_predictedPlan = null;
			_predictedWeights.Clear();
			_hasPrediction = false;
		}
		for (int i = 0; i < 6; i++)
		{
			_colors.Add((BPE_BubbleColor)i);
		}
		ConsciousnessManifestRegistry.Instance.Visit((ConsciousnessRevealEntry entry) =>
		{
			BubbleBarrierComponent bubbleBarrierComponent = default;
			int num;
			if (entry.Type == EConsciousnessRevealType.BubbleBarrier && context.RevealedTargetKeys.Contains(entry.TargetKey) && (entry.MatchSpecificScanType?.Invoke(profile.SpecificScanType) ?? (entry.SpecificScanType == profile.SpecificScanType)))
			{
				bubbleBarrierComponent = entry.GetTarget?.Invoke() as BubbleBarrierComponent;
				num = ((bubbleBarrierComponent == null) ? 1 : 0);
			}
			else
			{
				num = 1;
			}
			bool flag = (byte)num != 0;
			if (!flag)
			{
				BubbleBarrierDefine.EBubbleBarrierState barrierState = bubbleBarrierComponent.BarrierState;
				bool flag2 = ((barrierState == BubbleBarrierDefine.EBubbleBarrierState.None || barrierState == BubbleBarrierDefine.EBubbleBarrierState.Finished) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				return;
			}
			BubbleShotPlan bubbleShotPlan = NoLinq.FirstOrDefault<BubbleShotPlan>((IEnumerable<BubbleShotPlan>)context.PendingBubbleShots.Values, (Func<BubbleShotPlan, bool>)((BubbleShotPlan shot) => shot.BarrierEntityId == entry.EntityId));
			if (bubbleShotPlan != null && _predictedPlan != bubbleShotPlan)
			{
				_predictedPlan = bubbleShotPlan;
				_hasPrediction = bubbleBarrierComponent.PredictRemainingColorWeights(bubbleShotPlan, _colors, _predictedWeights);
			}
			IReadOnlyDictionary<BPE_BubbleColor, int> readOnlyDictionary;
			if (bubbleShotPlan != null && _hasPrediction)
			{
				readOnlyDictionary = _predictedWeights;
			}
			else
			{
				bubbleBarrierComponent.RuntimeWorld.CountColors(_colors, _barrierWeights);
				readOnlyDictionary = _barrierWeights;
			}
			int num2 = NoLinq.Sum(readOnlyDictionary.Values);
			context.HasBubbleBarrierColors |= num2 > 0;
			context.HasBubbleCoreTarget |= bubbleBarrierComponent.BarrierState == BubbleBarrierDefine.EBubbleBarrierState.CorePhase || num2 == 0;
			foreach (KeyValuePair<BPE_BubbleColor, int> item in readOnlyDictionary)
			{
				context.BubbleColorWeights[item.Key] = context.BubbleColorWeights.GetValueOrDefault(item.Key, 0) + item.Value;
			}
		});
		context.BubbleColorWeights[context.UniversalBubbleColor.Value] = NoLinq.Sum((IEnumerable<int>)context.BubbleColorWeights.Values);
	}

	public override void OnDeactivated(Entity entity)
	{
		EventSystem.Instance.RemoveWithTarget(entity, EEventName.ConsciousnessManifestBubbleColorWeight, RefreshWeights);
		ConsciousnessManifestContext context = Component.Context;
		context.BubbleColorWeights.Clear();
		context.RestrictBubbleColorsToBarriers = false;
		context.HasBubbleCoreTarget = false;
		context.HasBubbleBarrierColors = false;
		_predictedPlan = null;
		_predictedWeights.Clear();
		_hasPrediction = false;
	}
}
