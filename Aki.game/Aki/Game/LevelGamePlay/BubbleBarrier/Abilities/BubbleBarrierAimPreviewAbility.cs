using System.Collections.Generic;
using Aki.Game.LevelGamePlay.ConsciousnessManifest;
using AkiClient.Game.Aki.GamePlay.Bubble;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal sealed class BubbleBarrierAimPreviewAbility : BubbleBarrierAbilityBase
{
	private BubbleShotPlan? _lastPreviewPlan;

	public override bool NeedTickInternal => true;

	public BubbleBarrierAimPreviewAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	public override bool OnAddAbility(Entity entity)
	{
		if (base.OnAddAbility(entity))
		{
			BubbleShotPlan bubbleShotPlan = Component?.RuntimeAimPreviewPlan;
			if (bubbleShotPlan != null && Component.IsAimPreviewPlanValid(bubbleShotPlan))
			{
				return Component.RuntimeRenderer != null;
			}
		}
		return false;
	}

	public override void OnActivated(Entity entity)
	{
		SetConstantTickRequested(entity, requested: true);
		if (!UpdatePreview())
		{
			Component.ClearAimPreview();
		}
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		if (!UpdatePreview())
		{
			Component.ClearAimPreview();
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		SetConstantTickRequested(entity, requested: false);
		ClearPreview();
	}

	public override void OnDestroy(Entity entity)
	{
		SetConstantTickRequested(entity, requested: false);
		ClearPreview();
		base.OnDestroy(entity);
	}

	private bool UpdatePreview()
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		BubbleBarrierComponent component = Component;
		BubbleShotPlan runtimeAimPreviewPlan = component.RuntimeAimPreviewPlan;
		if (runtimeAimPreviewPlan == null || !component.IsAimPreviewPlanValid(runtimeAimPreviewPlan))
		{
			return false;
		}
		if (runtimeAimPreviewPlan == _lastPreviewPlan)
		{
			return true;
		}
		BubbleWorld runtimeWorld = component.RuntimeWorld;
		PDA_BubbleBarrierConfig_C? runtimeBubbleConfig = component.RuntimeBubbleConfig;
		float gridScale = runtimeWorld.GridScale;
		BubbleBarrierRenderContext runtimeRenderContext = component.RuntimeRenderContext;
		runtimeRenderContext.Ghost = new BubbleGhostRequest((float)runtimeAimPreviewPlan.AttachX * gridScale, (float)runtimeAimPreviewPlan.AttachY * gridScale, (float)runtimeAimPreviewPlan.AttachZ * gridScale, runtimeAimPreviewPlan.Color);
		HashSet<int> blinkHandles = runtimeRenderContext.BlinkHandles;
		blinkHandles.Clear();
		BPE_BubbleColor bPE_BubbleColor = TEnumAsByte<BPE_BubbleColor>.op_Implicit(runtimeBubbleConfig.UniversalBubbleColor);
		BPE_BubbleColor blockColor = TEnumAsByte<BPE_BubbleColor>.op_Implicit(runtimeBubbleConfig.BlockBubbleColor);
		bool flag = runtimeAimPreviewPlan.Color == bPE_BubbleColor;
		int num = (flag ? runtimeWorld.SimulateUniversalMatches(runtimeAimPreviewPlan.AttachX, runtimeAimPreviewPlan.AttachY, runtimeAimPreviewPlan.AttachZ, bPE_BubbleColor, blockColor) : runtimeWorld.SimulateMatch(runtimeAimPreviewPlan.AttachX, runtimeAimPreviewPlan.AttachY, runtimeAimPreviewPlan.AttachZ, runtimeAimPreviewPlan.Color, bPE_BubbleColor));
		if (flag ? (num > 0) : (num >= 3))
		{
			int[] array = (flag ? runtimeWorld.UniversalMatchResult : runtimeWorld.MatchResult);
			for (int i = ((!flag) ? 1 : 0); i < num; i++)
			{
				int num2 = array[i];
				if (num2 < runtimeWorld.Count)
				{
					int num3 = runtimeWorld.RenderHandle[num2];
					if (num3 != -1)
					{
						blinkHandles.Add(num3);
					}
				}
			}
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)component).Entity, EEventName.BubbleBarrierPreviewChanged);
		_lastPreviewPlan = runtimeAimPreviewPlan;
		return true;
	}

	private void ClearPreview()
	{
		if (Component != null)
		{
			Component.RuntimeRenderContext.Ghost = null;
			Component.RuntimeRenderContext.BlinkHandles.Clear();
			_lastPreviewPlan = null;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)Component).Entity, EEventName.BubbleBarrierPreviewChanged);
		}
	}
}
