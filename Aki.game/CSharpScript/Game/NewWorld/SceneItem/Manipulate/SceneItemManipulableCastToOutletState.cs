using System;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableCastToOutletState : SceneItemManipulableCastState
{
	private Entity? TargetInternal;

	public SceneItemManipulableCastToOutletState(SceneItemManipulatableComponent sceneItem, Nullable cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem, cameraShake, gamepadShake)
	{
	}

	public void SetTarget(Entity newValue)
	{
		TargetInternal = newValue;
	}

	public override void SetEnterCallback(Action callback)
	{
		EnterCallback = callback;
	}

	protected override void OnEnter()
	{
		Entity? targetInternal = TargetInternal;
		if (targetInternal == null || !((ObjectBase)targetInternal).Valid)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)32, "被控物进入CastToTarget时,没有设置目标", default(ReadOnlySpan<(string, object)>));
			return;
		}
		base.OnEnter();
		SceneItem.IsCanBeHeld = false;
		SceneItem.TargetActorComponent = TargetInternal.GetComponent<BaseActorComponent>();
		SceneItem.TargetOutletComponent = TargetInternal.GetComponent<SceneItemOutletComponent>();
		if (NeedNotifyServer)
		{
			LevelGamePlayController.Instance.ManipulatableBeCastOrDrop2Server(((ObjectBase)((EntityComponent)SceneItem).Entity).Id, (EControlState)2);
		}
		StartCast();
		CalcDirection();
	}

	protected override void OnTick(float delta)
	{
		Timer += delta;
		float num = MathUtils.Instance.Clamp(Timer / CastDuration, 0f, 1f);
		UCurveFloat? castCurve = SceneItem.CastCurve;
		if (castCurve != null && ((UnrealObject)castCurve).IsValid())
		{
			num = SceneItem.CastCurve.GetFloatValue(num);
		}
		UpdateLocation(num);
		UpdateRotation(num);
		CheckFinish();
	}

	protected override void OnExit()
	{
		base.OnExit();
		TargetInternal = null;
		SceneItem.StopSequence();
	}

	private void UpdateRotation(float alpha)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		float num = UKismetMathLibrary.Ease(0f, 1f, alpha, (EEasingFunc)7, 2f, 2);
		Rotator socketRotator = SceneItem.TargetOutletComponent.GetSocketRotator(((EntityComponent)SceneItem).Entity);
		Rotator val = Rotator.Create();
		Rotator.Lerp(StartRot, socketRotator, num, val);
		SceneItem.ActorComp.SetActorRotation(val.ToUeRotator(), "[ManipulableCastToOutletState.UpdateRotation]", sweep: false);
	}

	private void CheckFinish()
	{
		if ((Timer < CastDuration && CastDuration > 0f) || SceneItem.PlayingMatchSequence)
		{
			return;
		}
		if (SceneItem.MatchSequence != null)
		{
			SceneItem.PlayingMatchSequence = true;
			SceneItem.PlayMatchSequence(() =>
			{
				MatchOutlet();
				SceneItem.PlayingMatchSequence = false;
			}, reverse: false);
		}
		else
		{
			MatchOutlet();
		}
		if (FinishCallback != null)
		{
			FinishCallback();
		}
	}

	private void MatchOutlet()
	{
		SceneItem.ActivatedOutlet = SceneItem.TargetOutletComponent;
		SceneItem.ActivatedOutlet.EntityInSocket = SceneItem;
		Entity entity = ((EntityComponent)SceneItem.TargetOutletComponent).Entity;
		if (!SceneItem.ShouldPlayMismatchSequence(entity))
		{
			SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.MatchingOutlet, "CastToOutlet Finish");
			SceneItem.RequestAttachToOutlet();
		}
		else
		{
			SceneItem.CastFreeState.NeedResetPhysicsMode = false;
			SceneItem?.SetState(SceneItemManipulatableComponent.EManipulatableState.BeCastingFree, "CastToOutlet Finish");
			SceneItem?.TryPlayMismatchSequence(entity);
		}
	}
}
