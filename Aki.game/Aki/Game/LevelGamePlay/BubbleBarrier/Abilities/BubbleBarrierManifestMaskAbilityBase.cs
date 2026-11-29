using System;
using AkiClient.Game.Aki.GamePlay.Bubble;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.BubbleBarrier.Abilities;

internal abstract class BubbleBarrierManifestMaskAbilityBase : BubbleBarrierAbilityBase
{
	private float _fromAlpha;

	private float _targetAlpha;

	private double _startTimestamp;

	protected bool IsAnimating { get; private set; }

	public override bool NeedTickInternal => true;

	protected BubbleBarrierManifestMaskAbilityBase(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
	}

	protected void AnimateTo(float targetAlpha, bool immediate = false)
	{
		BubbleBarrierComponent component = Component;
		BubbleBarrierRenderContext runtimeRenderContext = component.RuntimeRenderContext;
		_fromAlpha = runtimeRenderContext.ManifestMaskAlpha;
		_targetAlpha = targetAlpha;
		_startTimestamp = TimerSystem.GameplayTimeInstance.Now;
		IsAnimating = !immediate && component.RuntimeBubbleConfig.ManifestRevealDuration > 0f && runtimeRenderContext.ManifestRevealRadius > 0f && !MathUtils.Instance.IsNearlyEqual((double)_fromAlpha, (double)targetAlpha, (double?)null);
		ApplyAlpha(IsAnimating ? _fromAlpha : targetAlpha);
		SetConstantTickRequested(((EntityComponent)component).Entity, IsAnimating);
	}

	protected void StopAnimation()
	{
		IsAnimating = false;
		SetConstantTickRequested(((EntityComponent)Component).Entity, requested: false);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		if (IsAnimating)
		{
			float num = Component.RuntimeBubbleConfig.ManifestRevealDuration * 1000f;
			float num2 = (float)Math.Max(TimerSystem.GameplayTimeInstance.Now - _startTimestamp, 0.0) / num;
			float num3 = ((_targetAlpha > _fromAlpha) ? Math.Min(_fromAlpha + num2, _targetAlpha) : Math.Max(_fromAlpha - num2, _targetAlpha));
			IsAnimating = !MathUtils.Instance.IsNearlyEqual((double)num3, (double)_targetAlpha, (double?)null);
			ApplyAlpha(num3);
			if (!IsAnimating)
			{
				SetConstantTickRequested(entity, requested: false);
			}
		}
	}

	protected void ApplyAlpha(float alpha)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		BubbleBarrierComponent? component = Component;
		PDA_BubbleBarrierConfig_C runtimeBubbleConfig = component.RuntimeBubbleConfig;
		BubbleBarrierRenderContext runtimeRenderContext = component.RuntimeRenderContext;
		runtimeRenderContext.ManifestMaskAlpha = alpha;
		float num;
		if (!(alpha >= 1f))
		{
			if (!(alpha <= 0f))
			{
				UCurveFloat? manifestRevealCurve = runtimeBubbleConfig.ManifestRevealCurve;
				num = Math.Clamp((manifestRevealCurve != null) ? manifestRevealCurve.GetFloatValue(alpha) : alpha, 0f, 1f);
			}
			else
			{
				num = 0f;
			}
		}
		else
		{
			num = 1f;
		}
		float num2 = num;
		float num3 = runtimeRenderContext.ManifestRevealRadius * num2;
		FName centerMaskRadiusName = runtimeBubbleConfig.CenterMaskRadiusName;
		for (int i = 0; i < 6; i++)
		{
			UInstancedStaticMeshComponent? obj = runtimeRenderContext.Isms[i];
			if (obj != null)
			{
				((UMeshComponent)obj).SetScalarParameterValueOnMaterials(centerMaskRadiusName, num3);
			}
		}
	}
}
