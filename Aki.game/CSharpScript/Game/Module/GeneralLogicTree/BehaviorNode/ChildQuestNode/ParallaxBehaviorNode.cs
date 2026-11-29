using System;
using Aki.TDConfigMgr.Quest;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class ParallaxBehaviorNode(int nodeId) : TickBehaviorNode(nodeId)
{
	private const string EMISSION_PARAM_NAME = "E_Action_EmissionColor";

	private Vector? PointA;

	private Vector? PointB;

	private readonly Vector2D ScreenPointA = Vector2D.Create();

	private readonly Vector2D ScreenPointB = Vector2D.Create();

	private IParallaxAlignQuestCondition? Config;

	private float FixingTime;

	private bool IsFinish;

	private SceneItemActorComponent? ActorComponent;

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		if (base.OnCreate(nodeConfig))
		{
			IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
			if (val != null)
			{
				IQuestCondition condition = val.Condition;
				IParallaxAlignQuestCondition val2 = (IParallaxAlignQuestCondition)(object)((condition is IParallaxAlignQuestCondition) ? condition : null);
				if (val2 == null)
				{
					return false;
				}
				Config = val2;
				if (Config == null)
				{
					return false;
				}
				PointA = Vector.Create((double)Config.SourcePos.X.GetValueOrDefault(), (double)Config.SourcePos.Y.GetValueOrDefault(), (double)Config.SourcePos.Z.GetValueOrDefault());
				PointB = Vector.Create((double)Config.TargetPos.X.GetValueOrDefault(), (double)Config.TargetPos.Y.GetValueOrDefault(), (double)Config.TargetPos.Z.GetValueOrDefault());
				return base.OnCreate(nodeConfig);
			}
		}
		return false;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		IsFinish = false;
		int valueOrDefault = Config.BallEntity.GetValueOrDefault();
		if (valueOrDefault != 0)
		{
			int entityIdByPbDataId = CreatureModel.Instance.GetEntityIdByPbDataId(valueOrDefault);
			if (entityIdByPbDataId != 0)
			{
				ActorComponent = EntitySystem.Instance.GetComponent<SceneItemActorComponent>(entityIdByPbDataId);
			}
		}
		base.OnStart(reason);
	}

	protected override void OnEnd(bool bFinished)
	{
		IsFinish = true;
		base.OnEnd(bFinished);
	}

	protected override void OnTick(float delta)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (IsFinish)
		{
			return;
		}
		FVector2D val = new FVector2D();
		APlayerController? playerController = Global.PlayerController;
		FVectorDouble val2 = PointA.ToUeVector(false);
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val2, ref val, false))
		{
			FixingTime = 0f;
			return;
		}
		ScreenPointA.FromUeVector2D((IVector2D)(object)val);
		APlayerController? playerController2 = Global.PlayerController;
		val2 = PointB.ToUeVector(false);
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController2, ref val2, ref val, false))
		{
			FixingTime = 0f;
			return;
		}
		ScreenPointB.FromUeVector2D((IVector2D)(object)val);
		int valueOrDefault = Config.BallEntity.GetValueOrDefault();
		if (ActorComponent == null && valueOrDefault != 0)
		{
			int entityIdByPbDataId = CreatureModel.Instance.GetEntityIdByPbDataId(valueOrDefault);
			if (entityIdByPbDataId != 0)
			{
				ActorComponent = EntitySystem.Instance.GetComponent<SceneItemActorComponent>(entityIdByPbDataId);
			}
		}
		APlayerController? playerController3 = Global.PlayerController;
		int num = 0;
		int num2 = 0;
		playerController3.GetViewportSize(ref num, ref num2);
		double num3 = Math.Max(Math.Abs(ScreenPointA.X - ScreenPointB.X) / (double)num, Math.Abs(ScreenPointA.Y - ScreenPointB.Y) / (double)num2);
		if (ActorComponent != null)
		{
			float num4 = (float)MathCommon.Clamp((num3 - (double)Config.ErrorRange) / (double)(Config.BrightnessAdjustRange.Value - Config.ErrorRange), 0.0, 1.0);
			float valueOrDefault2 = Config.DefaultBrightness.GetValueOrDefault();
			if (Config.FinalColor != null)
			{
				float value = Config.FinalColor.R.Value;
				float value2 = Config.FinalColor.G.Value;
				float value3 = Config.FinalColor.B.Value;
				float value4 = Config.FinalColor.A.Value;
				float r = MathCommon.Lerp(valueOrDefault2 * value, value, 1f - num4) / 255f;
				float g = MathCommon.Lerp(valueOrDefault2 * value2, value2, 1f - num4) / 255f;
				float b = MathCommon.Lerp(valueOrDefault2 * value3, value3, 1f - num4) / 255f;
				float a = MathCommon.Lerp(valueOrDefault2 * value4, value4, 1f - num4);
				ActorComponent.UpdateInteractionMaterialColorParam("E_Action_EmissionColor", r, g, b, a);
			}
			else
			{
				float num5 = MathCommon.Lerp(valueOrDefault2, 1f, 1f - num4);
				ActorComponent.UpdateInteractionMaterialColorParam("E_Action_EmissionColor", num5, num5, num5);
			}
		}
		if (num3 > (double)Config.ErrorRange)
		{
			FixingTime = 0f;
			return;
		}
		FixingTime += delta;
		float valueOrDefault3 = Config.FixationTime.GetValueOrDefault();
		if (valueOrDefault3 == 0f || FixingTime >= valueOrDefault3 * 1000f)
		{
			SubmitNode();
			IsFinish = true;
		}
	}
}
