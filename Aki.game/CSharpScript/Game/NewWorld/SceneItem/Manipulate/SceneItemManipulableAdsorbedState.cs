using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableAdsorbedState(SceneItemManipulatableComponent sceneItem) : SceneItemManipulableBaseState(sceneItem)
{
	private bool IsInit;

	private UCurveFloat? AdsorptionCurve;

	private float AdsorptionCurveLength;

	private float AdsorbTimer;

	private bool IsFirst = true;

	private readonly Vector StartLoc = Vector.Create();

	private readonly Vector EndLoc = Vector.Create();

	private readonly Vector CurrentLoc = Vector.Create();

	private readonly Rotator StartRot = Rotator.Create();

	private readonly Rotator EndRot = Rotator.Create();

	private readonly Rotator CurrentRot = Rotator.Create();

	protected override void OnEnter()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		SceneItem.ClearCastDestroyTimer();
		SceneItem.TryAddTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.底座中"]);
		SceneItem.IsCanBeHeld = true;
		OpenPhysicsSplit();
		PropComp.IsMoving = false;
		if (!FNameUtil.IsNothing(SceneItem.ManipulateBaseConfig.待机状态碰撞预设))
		{
			SceneItem.ActorComp.GetPrimitiveComponent().SetCollisionProfileName(SceneItem.ManipulateBaseConfig.待机状态碰撞预设, true);
		}
		if (!IsInit)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("PbDataId", SceneItem?.ActorComp?.CreatureData.GetPbDataId());
			instance.Error((ELogModule)76, (ELogAuthor)32, "被控物进入被吸附状态之前未初始化吸附配置", new ReadOnlySpan<(string, object)>(in reference));
		}
		SceneItem.ForceMoving = true;
		SceneItem.ResetForceDisplace();
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
		AdsorbTimer = 0f;
		IsFirst = true;
		Rotator startRot = StartRot;
		FRotator actorRotation = SceneItem.ActorComp.ActorRotation;
		startRot.DeepCopy(ref actorRotation);
	}

	protected override void OnExit()
	{
		base.OnExit();
		SceneItem.ForceMoving = false;
		IsInit = false;
	}

	protected override void OnTick(float delta)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (IsFirst)
		{
			StartLoc.DeepCopy(SceneItem.ActorComp.ActorLocationProxy);
			IsFirst = false;
		}
		AdsorbTimer += delta;
		AdsorbTimer = Math.Min(AdsorbTimer, AdsorptionCurveLength);
		float floatValue = AdsorptionCurve.GetFloatValue(AdsorbTimer / AdsorptionCurveLength);
		Vector.Lerp(StartLoc, EndLoc, (double)floatValue, CurrentLoc);
		Rotator.Lerp(StartRot, EndRot, floatValue, CurrentRot);
		SceneItem.ActorComp.SetActorLocationAndRotation(CurrentLoc.ToUeVector(false), CurrentRot.ToUeRotator(), "[SceneItemOutletComponent.EntityMoveTickHandle]");
		if (AdsorbTimer >= AdsorptionCurveLength)
		{
			MatchOutlet();
			SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.MatchingOutlet, "AdsorbState over time");
		}
	}

	public void InitAdsorptionConfig(UCurveFloat? adsorptionCurve, Vector endLoc, Rotator endRot)
	{
		IsInit = true;
		AdsorptionCurve = adsorptionCurve;
		if (adsorptionCurve != null)
		{
			float num = 0f;
			float adsorptionCurveLength = 0f;
			((UCurveBase)adsorptionCurve).GetTimeRange(ref num, ref adsorptionCurveLength);
			AdsorptionCurveLength = adsorptionCurveLength;
		}
		EndLoc.DeepCopy(endLoc);
		EndRot.DeepCopy(endRot);
	}

	private void MatchOutlet()
	{
		SceneItem.ActivatedOutlet = SceneItem.TargetOutletComponent;
		SceneItem.ActivatedOutlet.EntityInSocket = SceneItem;
		SceneItem.RequestAttachToOutlet();
	}
}
