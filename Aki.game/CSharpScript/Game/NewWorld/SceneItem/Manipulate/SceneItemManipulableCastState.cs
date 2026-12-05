using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Manipulate;

public class SceneItemManipulableCastState : SceneItemManipulableBaseState
{
	private readonly Nullable CameraShake;

	private readonly UKuroForceFeedbackEffect? GamepadShake;

	protected float CastDuration = -0f;

	protected Vector? CastRotAxis;

	protected Vector? StartLoc;

	protected Rotator? StartRot;

	protected bool IsUsePath;

	protected float PathScaleFactor = -0f;

	protected Vector? CastDirection;

	protected Action? FinishCallback;

	protected Action<AActor?, AActor?, FVector, FHitResult>? HitCallback;

	private readonly Vector CastHorizontalDirection = Vector.Create();

	private readonly Vector CastVerticalDirection = Vector.Create();

	protected bool AfterHit;

	public bool NeedResetPhysicsMode = true;

	public bool NeedNotifyServer = true;

	private readonly Dictionary<int, TimerHandle> CueTimerHandles = new Dictionary<int, TimerHandle>();

	private BaseGameplayCueComponent? CueComp;

	public SceneItemManipulableCastState(SceneItemManipulatableComponent sceneItem, Nullable cameraShake, UKuroForceFeedbackEffect? gamepadShake)
		: base(sceneItem)
	{
		CameraShake = cameraShake;
		GamepadShake = gamepadShake;
	}

	public void SetFinishCallback(Action callback)
	{
		FinishCallback = callback;
	}

	public void SetHitCallback(Action<AActor?, AActor?, FVector, FHitResult> callback)
	{
		HitCallback = callback;
	}

	public virtual void SetEnterCallback(Action callback)
	{
		EnterCallback = callback;
	}

	protected override void OnEnter()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected Obj, but got Unknown
		StartCameraShake(CameraShake);
		StartGamepadShake(GamepadShake);
		Timer = 0f;
		AfterHit = false;
		((FSparseDelegate)SceneItem.ActorComp.Owner.OnActorHit).Clear();
		if (HitCallback != null)
		{
			SceneItem.ActorComp.Owner.OnActorHit.Add(HitCallback);
			SceneItem.ActorComp.Owner.OnActorHit.Add((Action<AActor, AActor, FVector, FHitResult>)ModifyAfterHit);
		}
		SceneItem.NeedRemoveControllerId = true;
		SceneItem.OnCastItem();
		SceneItem.TryAddTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.抛出中"]);
		if (!FNameUtil.IsNothing(SceneItem.ManipulateBaseConfig.投掷状态碰撞预设))
		{
			SceneItem.ActorComp.GetPrimitiveComponent().SetCollisionProfileName(SceneItem.ManipulateBaseConfig.投掷状态碰撞预设, true);
		}
		if (SceneItem.ManipulateBaseConfig.投掷状态CueId == null || SceneItem.ManipulateBaseConfig.投掷状态CueId.Num() <= 0)
		{
			return;
		}
		TsBaseCharacter? baseCharacter = Global.BaseCharacter;
		object cueComp;
		if (baseCharacter == null)
		{
			cueComp = null;
		}
		else
		{
			Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
			cueComp = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<BaseGameplayCueComponent>() : null);
		}
		CueComp = (BaseGameplayCueComponent?)cueComp;
		if (CueComp == null)
		{
			return;
		}
		Enumerator<int, float> enumerator = SceneItem.ManipulateBaseConfig.投掷状态CueId.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (num3, num4) = enumerator.Current;
				if (num4 <= 0f)
				{
					continue;
				}
				int cueHandleId = CueComp.AddCue(num3);
				if (cueHandleId != 0)
				{
					TimerHandle val = TimerSystem.Instance.Delay((TTimerAction)RemoveCueFunc, num4 * (float)TimeUtil.Instance.InverseMillisecond, (Stat)null, (string)null, true, 1f);
					if (val == null)
					{
						Log.Instance.Error((ELogModule)74, (ELogAuthor)32, "创建TimerHandle失败", new ReadOnlySpan<(string, object)>(("CueId", (object)num3)));
						CueComp.RemoveCueByHandle(cueHandleId);
					}
					else
					{
						CueTimerHandles.Add(cueHandleId, val);
					}
				}
				void RemoveCueFunc(float _)
				{
					CueTimerHandles.Remove(cueHandleId);
					CueComp?.RemoveCueByHandle(cueHandleId);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void ModifyAfterHit(AActor? selfActor, AActor? otherActor, FVector vector, FHitResult hitResult)
	{
		AfterHit = true;
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnExit()
	{
		StopCameraShake();
		StopGamepadShake(GamepadShake);
		SceneItem.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.属性.抛出中"]);
		NeedResetPhysicsMode = true;
		NeedNotifyServer = true;
		if (HitCallback != null)
		{
			((FSparseDelegate)SceneItem.ActorComp.Owner.OnActorHit).Clear();
		}
		if (CueTimerHandles != null && CueTimerHandles.Count > 0)
		{
			foreach (KeyValuePair<int, TimerHandle> cueTimerHandle in CueTimerHandles)
			{
				TimerSystem.Instance.Remove(cueTimerHandle.Value);
				CueComp?.RemoveCueByHandle(cueTimerHandle.Key);
			}
			CueTimerHandles.Clear();
		}
		CueComp = null;
	}

	protected void StartCast()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		double num = Vector.Dist(SceneItem.ActorComp.ActorLocationProxy, SceneItem.TargetActorComponent.ActorLocationProxy);
		float num2 = 1f;
		IThrowMotion motionConfig = SceneItem.Config.ThrowCfg.MotionConfig;
		if ((int)motionConfig.Type == 0)
		{
			num2 = ((IProjectileMotion)((motionConfig is IProjectileMotion) ? motionConfig : null)).Velocity;
		}
		CastDuration = (float)(num / (double)num2);
		CastRotAxis = Vector.Create((IVector)(object)UKismetMathLibrary.RandomUnitVector());
		StartLoc = Vector.Create((IVector)(object)SceneItem.ActorComp.ActorLocation);
		StartRot = Rotator.Create((IRotator)(object)SceneItem.ActorComp.ActorRotation);
		SceneItem.ActorComp.PhysicsMode = SceneItemActorComponent.EPhysicsMode.Kinematic;
	}

	protected void CalcDirection()
	{
		SceneItem.CalcCastTargetPoint();
		Vector val = Vector.Create((IVector)(object)SceneItem.CastTargetLocation);
		val.SubtractionEqual(StartLoc);
		UCurveVector? 投掷运动轨迹曲线 = SceneItem.ManipulateBaseConfig.投掷运动轨迹曲线;
		if (投掷运动轨迹曲线 != null && ((UnrealObject)投掷运动轨迹曲线).IsValid())
		{
			IsUsePath = val.Size() > (double)ManipulateConfig.Instance.DontUseLineDistance;
		}
		PathScaleFactor = (float)val.Size();
		val.Normalize(9.99999993922529E-09);
		CastDirection = Vector.Create((IVector)(object)val);
		Vector val2 = Vector.Create();
		Vector val3 = Vector.Create((IVector)(object)Vector.UpVectorProxy);
		GravityUtils.Instance.RotatedVectorByActorInitGravity(SceneItem.ActorComp, val3);
		CastDirection.CrossProduct(val3, val2);
		val2.CrossProduct(CastDirection, CastVerticalDirection);
		CastVerticalDirection.Normalize(9.99999993922529E-09);
		CastVerticalDirection.CrossProduct(CastDirection, CastHorizontalDirection);
		CastHorizontalDirection.Normalize(9.99999993922529E-09);
	}

	protected virtual void UpdateRotationAccordingToVelocity()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (SceneItem.ManipulateBaseConfig.随速度调整朝向 && !AfterHit)
		{
			FVector componentVelocity = ((USceneComponent)SceneItem.ActorComp.GetPrimitiveComponent()).GetComponentVelocity();
			componentVelocity.Normalize(1E-08f);
			FVectorDouble val = UKismetMathLibrary.Conv_VectorToVectorDouble(componentVelocity);
			FVectorDouble actorLocation = SceneItem.ActorComp.ActorLocation;
			FVectorDouble actorLocation2 = SceneItem.ActorComp.ActorLocation;
			FVectorDouble val2 = (ref actorLocation2) + (ref val);
			FRotator value = UKismetMathLibrary.D_FindLookAtRotation(ref actorLocation, ref val2);
			SceneItem.ActorComp.SetActorRotation(value, "[ManipulableCastState.UpdateRotationAccordingToVelocity]", sweep: false);
		}
	}

	protected virtual void UpdateLocation(float alpha)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (!SceneItem.PlayingMatchSequence)
		{
			Vector val = Vector.Create();
			if (IsUsePath)
			{
				Vector val2 = Vector.Create((IVector)(object)SceneItem.ManipulateBaseConfig.投掷运动轨迹曲线.GetVectorValue(alpha));
				val2.MultiplyEqual((double)PathScaleFactor);
				Vector val3 = Vector.Create();
				Vector val4 = Vector.Create();
				Vector val5 = Vector.Create();
				CastDirection.Multiply(val2.X, val3);
				CastHorizontalDirection.Multiply(val2.Y, val4);
				CastVerticalDirection.Multiply(val2.Z, val5);
				val.AdditionEqual(val3).AdditionEqual(val4).AdditionEqual(val5);
				val.AdditionEqual(StartLoc);
			}
			else
			{
				float num = 3f;
				float num2 = UKismetMathLibrary.Ease(0f, 1f, alpha, (EEasingFunc)6, num, 2);
				Vector.Lerp(StartLoc, SceneItem.CastTargetLocation, (double)num2, val);
			}
			SceneItem.ActorComp.SetActorLocation(val.ToUeVector(false), "[ManipulableCastState.UpdateLocation]", HitCallback != null);
		}
	}

	public bool HasHitCallback()
	{
		return HitCallback != null;
	}

	public void CallHitCallback(AActor? selfActor, AActor? otherActor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		HitCallback?.Invoke(selfActor, otherActor, new FVector(), new FHitResult());
	}
}
