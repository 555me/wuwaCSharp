using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.World.Controller;
using UnrealEngine;

public class VehicleMoveComponent : EntityComponent
{
	private const float MIN_MOVE_SPEED = 20f;

	private const float INVALID_FORCE_SPEED = -100000000f;

	[StaticVariableRuleIgnore]
	private static readonly int[] cannotResponseInputTag = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"],
		GameplayTagDefine.EGameplayTagId["功能.功能制作.被击硬直时间"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"],
		GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]
	};

	private static readonly FLinearColor splineDebugColor = new FLinearColor(1f, 0f, 0f, 1f);

	private const float HEIGHT_DETECT = 500f;

	private const string PROFILE_KEY = "VehicleMoveComponent_GetHeightAboveGround";

	protected VehicleActorComponent? ActorComp;

	protected VehicleAnimationComponent? AnimComp;

	protected BaseTagComponent? TagComponent;

	protected VehicleAudioComponent? AudioComp;

	protected UeVehicleMovementTickManageComponent? UeMovementMgrComp;

	public UKuroVehicleMovementComponent? VehicleMovement;

	protected int UeMovementDisableHandle;

	protected bool AutoUpdateUeMovementTickState = true;

	public bool IsMoving;

	public bool HasMoveInput;

	public bool IsSpecialMove;

	public bool IsMovePath;

	protected float DeltaTimeSeconds;

	protected bool IsStopInternal;

	protected Vector ForceSpeed = Vector.Create(-100000000.0, -100000000.0, -100000000.0);

	protected UTraceSphereElement? SphereTrace;

	protected float CharHeightAboveGround = -1f;

	protected float CharHeightAboveGroundDetectHeight = -1f;

	protected float CharHeightAboveWater = -1f;

	protected float CharHeightAboveWaterDetectHeight = -1f;

	public float Speed;

	public float AimYawRate;

	public Vector Acceleration = Vector.Create();

	protected float PreviousAimYaw;

	protected readonly Vector PreviousVelocity = Vector.Create();

	protected float TurnRate = 1f;

	protected bool CanMoveWithDistanceInternal = true;

	protected bool CanMoveFromInputInternal = true;

	protected float AdditiveTurnYaw;

	protected float AdditiveTurnYawCache;

	protected float AdditiveTurnDuration;

	protected float AdditiveTurnElapsedTime;

	protected int CannotResponseInputCount;

	protected readonly List<ITagTask> CanResponseInputTasks = new List<ITagTask>();

	protected readonly Vector GravityDirectInternal = Vector.Create(0.0, 0.0, -1.0);

	protected readonly Vector GravityUpInternal = Vector.Create(0.0, 0.0, 1.0);

	protected bool IsStandardGravityInternal = true;

	protected SplineCurve? DebugCurve;

	public bool IsSummoningPerform;

	protected SEntityProperty? CreatureProperty;

	protected Vector TmpVector = Vector.Create();

	protected Vector TmpVector2 = Vector.Create();

	protected Rotator TmpRotator = Rotator.Create();

	protected Transform TmpTrans = Transform.Create();

	protected Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float DefaultGravityScale = 2f;

	protected float StopMoveContinuousTime;

	private readonly float DisableUeMovementComponentAfterStopTime = 1000f;

	public bool CanMoveFromInput
	{
		get
		{
			return CanMoveFromInputInternal;
		}
		set
		{
			CanMoveFromInputInternal = value;
		}
	}

	public Vector GravityDirect => GravityDirectInternal;

	public Vector GravityUp => GravityUpInternal;

	public bool IsStandardGravity => IsStandardGravityInternal;

	public bool CanMoveWithDistance => CanMoveWithDistanceInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private void OnTagChanged(int tagId, bool tagExist)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (tagExist)
		{
			UKuroVehicleMovementComponent? vehicleMovement = VehicleMovement;
			if (vehicleMovement != null && (int)vehicleMovement.MotorSubState == 5)
			{
				VehicleMovement.SetMotorSubState((EMotorSubState)3);
			}
		}
	}

	protected override bool OnInit()
	{
		IsStandardGravityInternal = true;
		GravityDirectInternal.Set(0.0, 0.0, -1.0);
		GravityUpInternal.Set(0.0, 0.0, 1.0);
		return true;
	}

	protected override bool OnStart()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Invalid comparison between Unknown and I4
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
		TagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		AudioComp = ((EntityComponent)this).Entity.GetComponent<VehicleAudioComponent>();
		InitCreatureProperty();
		UeMovementMgrComp = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
		UeMovementDisableHandle = ((EntityComponent)UeMovementMgrComp).Disable("载具出生时默认关闭移动组件");
		UActorComponent componentByClass = ((AActor)ActorComp.Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroVehicleMovementComponent.StaticClass()));
		VehicleMovement = (UKuroVehicleMovementComponent?)(object)((componentByClass is UKuroVehicleMovementComponent) ? componentByClass : null);
		if (VehicleMovement == null)
		{
			return false;
		}
		Vector gravityDirectInternal = GravityDirectInternal;
		FVector val = VehicleMovement.Kuro_GetGravityDirect();
		gravityDirectInternal.FromUeVector(ref val);
		IsStandardGravityInternal = Math.Abs(GravityDirectInternal.Z + 1.0) < 1E-08;
		if (IsStandardGravityInternal)
		{
			GravityDirectInternal.Set(0.0, 0.0, -1.0);
		}
		GravityDirectInternal.UnaryNegation(GravityUpInternal);
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			BaseInfoComponent? baseInfo = actorComp.CreatureData.GetBaseInfo();
			if ((int)((baseInfo != null) ? baseInfo.Category.VehicleType : ((Nullable)null)).GetValueOrDefault() == 5)
			{
				DefaultGravityScale = VehicleMovement.GravityScale;
				goto IL_0184;
			}
		}
		VehicleMovement.GravityScale = DefaultGravityScale;
		goto IL_0184;
		IL_0184:
		CannotResponseInputCount = 0;
		if (TagComponent != null)
		{
			int[] array = cannotResponseInputTag;
			foreach (int num in array)
			{
				if (TagComponent.HasTag(num))
				{
					CannotResponseInputCount++;
				}
				CanResponseInputTasks.Add(TagComponent.ListenForTagAddOrRemove(num, OnResponseInputTagsChanged));
			}
		}
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
		TagComponent.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用翱翔"], OnTagChanged);
		return true;
	}

	protected override void OnActivate()
	{
		EntityComponentPb? valueOrDefault = ActorComp.CreatureData.ComponentDataMap.GetValueOrDefault("EntityMoveSplineComponentPb");
		EntityMoveSplineComponentPb val = ((valueOrDefault != null) ? valueOrDefault.EntityMoveSplineComponentPb : null);
		if (val != null)
		{
			SyncSplineMoveController.Instance.SyncVehicleMoveAlongPath(((EntityComponent)this).Entity, val.SplineEntityId);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		CharHeightAboveGround = -1f;
		CharHeightAboveGroundDetectHeight = -1f;
		CharHeightAboveWater = -1f;
		CharHeightAboveWaterDetectHeight = -1f;
		DrawDebugCurve();
		((EntityComponent)this).OnTick(delta);
		CanMoveWithDistanceInternal = ((EntityComponent)this).Entity.DistanceWithCamera <= 7000f;
		if (ActorComp == null)
		{
			return;
		}
		DeltaTimeSeconds = delta * 0.001f;
		if (IsSpecialMove)
		{
			return;
		}
		if (IsStopInternal)
		{
			Speed = 0f;
		}
		else
		{
			Speed = (float)ActorComp.ActorVelocityProxy.Size();
		}
		IsMoving = Speed > 20f;
		if (!IsMovePath)
		{
			AudioComp?.UpdateVehicleMoveSound(Speed, ActorComp.Owner);
		}
		UpdateUeMovementDisableState(delta);
		int num;
		if (((EntityComponent)this).Entity.GetTickInterval() > 1)
		{
			VehicleAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid)
			{
				num = (ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f) ? 1 : 0);
				goto IL_011d;
			}
		}
		num = 0;
		goto IL_011d;
		IL_011d:
		bool flag = (byte)num != 0;
		Nullable val = null;
		if (flag)
		{
			val = AnimComp.GetMeshTransform();
		}
		if (CanResponseInput())
		{
			SetInfoVar();
			CacheVar();
		}
		else
		{
			HasMoveInput = false;
		}
		if (ActorComp.IsMoveAutonomousProxy)
		{
			if (flag && IsMoving)
			{
				AnimComp.SetModelBuffer(val.Value, delta);
			}
			SetInputOrder();
		}
	}

	protected override bool OnEnd()
	{
		foreach (ITagTask canResponseInputTask in CanResponseInputTasks)
		{
			canResponseInputTask.EndTask();
		}
		CanResponseInputTasks.Clear();
		StopMove();
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
		TagComponent.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用翱翔"], OnTagChanged);
		return true;
	}

	protected void SetInfoVar()
	{
		if ((double)DeltaTimeSeconds > 1E-08)
		{
			Acceleration.DeepCopy(ActorComp.ActorVelocityProxy);
			Acceleration.SubtractionEqual(PreviousVelocity);
			Acceleration.DivisionEqual((double)DeltaTimeSeconds);
			AimYawRate = Math.Abs(ActorComp.ActorRotationProxy.Yaw - PreviousAimYaw) / DeltaTimeSeconds;
		}
		HasMoveInput = GravityUtils.Instance.GetPlanarSizeSquared2dForActor(ActorComp, ActorComp.InputDirectProxy) > 1E-08;
	}

	protected void CacheVar()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		PreviousVelocity.DeepCopy(ActorComp.ActorVelocityProxy);
		PreviousAimYaw = ActorComp.ActorRotation.Yaw;
	}

	protected void InitCreatureProperty()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureProperty = component.GetEntityPropertyConfig();
		VehicleActorComponent? actorComp = ActorComp;
		UCharacterMovementComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).CharacterMovement : null);
		if (val != null)
		{
			val.Mass = CreatureProperty.重量;
			val.HitPriority = CreatureProperty.碰撞优先级;
			val.GoThroughPriority = CreatureProperty.穿透优先级;
		}
	}

	public void SetGravityDirect(IVector v, float overrideSmoothTime = -1f)
	{
		SetGravityDirectByNumber(((IVector2D)v).X, ((IVector2D)v).Y, v.Z, clearGround: true, overrideSmoothTime);
	}

	public void SetGravityDirectByNumber(double x, double y, double z, bool clearGround = true, float overrideSmoothTime = -1f)
	{
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		TmpVector.X = x;
		TmpVector.Y = y;
		TmpVector.Z = z;
		if (!TmpVector.Normalize(9.99999993922529E-09) || GravityDirectInternal.Equals(TmpVector, 9.999999747378752E-05))
		{
			return;
		}
		float timeLength = ((overrideSmoothTime > 0f) ? overrideSmoothTime : ((float)(Math.Acos(Vector.DotProduct(GravityDirectInternal, TmpVector)) / Math.PI * 500.0)));
		if (Vector.DotProduct(GravityDirectInternal, TmpVector) < -0.99)
		{
			Vector.VectorPlaneProject(ActorComp.ActorForwardProxy, GravityDirectInternal, TmpVector2);
			if (!TmpVector2.Normalize(9.99999993922529E-09))
			{
				Vector.VectorPlaneProject(ActorComp.ActorUpProxy, GravityDirectInternal, TmpVector2);
				TmpVector2.Normalize(9.99999993922529E-09);
			}
			Quat.ConstructorByAxisAngle(TmpVector2, (float)Math.PI, TmpQuat);
		}
		else
		{
			Quat.FindBetween(GravityDirectInternal, TmpVector, TmpQuat);
		}
		IsStandardGravityInternal = MathUtils.Instance.IsNearlyEqual(TmpVector.Z, -1.0, (double?)null);
		if (IsStandardGravityInternal)
		{
			GravityDirectInternal.Set(0.0, 0.0, -1.0);
		}
		else
		{
			GravityDirectInternal.DeepCopy(TmpVector);
		}
		GravityDirectInternal.UnaryNegation(GravityUpInternal);
		if (VehicleMovement != null)
		{
			VehicleMovement.Kuro_SetGravityDirect(GravityDirectInternal.ToUeVectorOld());
		}
		if (ActorComp.ActorUpProxy.DotProduct(TmpVector) > -0.9999)
		{
			TmpQuat.Multiply(ActorComp.ActorQuatProxy, TmpQuat2);
			TmpQuat2.Rotator(TmpRotator);
			if (AnimComp != null)
			{
				AnimComp.SetLocationAndRotatorWithKeepingModelBuffer(ActorComp.ActorLocationProxy.ToUeVector(false), TmpRotator.ToUeRotator(), timeLength, "SetGravity");
			}
			else
			{
				ActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "SetGravity", sweep: false);
			}
		}
		TmpQuat.RotateVector(ActorComp.InputDirectProxy, TmpVector);
		ActorComp.SetInputDirect((IVector)(object)TmpVector);
		TmpQuat.RotateVector(ActorComp.InputFacingProxy, TmpVector);
		ActorComp.SetInputFacing(TmpVector);
		ActorComp.ResetGravityRelatedCachedTime();
	}

	public void SetGravityDirectWithoutRotate(IVector v)
	{
		SetGravityDirectWithoutRotateByNumber(((IVector2D)v).X, ((IVector2D)v).Y, v.Z);
	}

	public void SetGravityDirectWithoutRotateByNumber(double x, double y, double z, bool clearGround = true)
	{
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		TmpVector.X = x;
		TmpVector.Y = y;
		TmpVector.Z = z;
		if (TmpVector.Normalize(9.99999993922529E-09) && !GravityDirectInternal.Equals(TmpVector, 9.999999747378752E-05))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Input", TmpVector);
			buffer[1] = ("Current", GravityDirectInternal);
			instance.Error((ELogModule)86, (ELogAuthor)6, "SetGravityDirectWithoutRotateByNumber", (ReadOnlySpan<(string, object)>)buffer);
			IsStandardGravityInternal = MathUtils.Instance.IsNearlyEqual(TmpVector.Z, -1.0, (double?)null);
			if (IsStandardGravityInternal)
			{
				GravityDirectInternal.Set(0.0, 0.0, -1.0);
			}
			else
			{
				GravityDirectInternal.DeepCopy(TmpVector);
			}
			GravityDirectInternal.UnaryNegation(GravityUpInternal);
			if (VehicleMovement != null)
			{
				VehicleMovement.Kuro_SetGravityDirect(GravityDirectInternal.ToUeVectorOld());
			}
			ActorComp.ResetGravityRelatedCachedTime();
		}
	}

	public bool CanResponseInput()
	{
		return CannotResponseInputCount == 0;
	}

	protected void OnResponseInputTagsChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			if (CannotResponseInputCount == 0)
			{
				HasMoveInput = false;
			}
			CannotResponseInputCount++;
		}
		else
		{
			CannotResponseInputCount--;
		}
	}

	protected float SpeedScaled(float speed)
	{
		return speed;
	}

	public void ApplyForceSpeedAndRecordSpeed()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (ForceSpeed.X != -100000000.0)
		{
			if (ForceSpeed.ContainsNaN())
			{
				Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "ForceSpeed Nan.", new ReadOnlySpan<(string, object)>(("V", (object)ForceSpeed)));
			}
			else
			{
				((UMovementComponent)VehicleMovement).Velocity = ForceSpeed.ToUeVectorOld();
			}
			ActorComp.ResetCachedVelocityTime();
			ForceSpeed.X = -100000000.0;
		}
	}

	public void SetForceSpeed(IVector speed)
	{
		if (VectorExtension.ContainsNaN(speed))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "SetForceSpeed Contains NaN", new ReadOnlySpan<(string, object)>(("speed", (object)speed)));
		}
		ForceSpeed.DeepCopy(speed);
		if (ActorComp != null)
		{
			ActorComp.SetActorVelocity(ForceSpeed);
			ActorComp.ResetCachedVelocityTime();
		}
	}

	protected virtual void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && info.IsRolePassenger())
		{
			AutoUpdateUeMovementTickState = false;
			if (UeMovementDisableHandle != 0)
			{
				((EntityComponent)UeMovementMgrComp).Enable((int?)UeMovementDisableHandle, "进入载具主动启用移动组件Tick");
				UeMovementDisableHandle = 0;
			}
		}
	}

	protected virtual void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver && info.IsRolePassenger())
		{
			AutoUpdateUeMovementTickState = true;
		}
	}

	public void EnableUeMovementTick(string reason)
	{
		if (AutoUpdateUeMovementTickState && UeMovementMgrComp != null && UeMovementDisableHandle != 0)
		{
			((EntityComponent)UeMovementMgrComp).Enable((int?)UeMovementDisableHandle, reason);
			UeMovementDisableHandle = 0;
			StopMoveContinuousTime = 0f;
		}
	}

	public void DisableUeMovementTick(string reason)
	{
		if (AutoUpdateUeMovementTickState && UeMovementMgrComp != null)
		{
			if (UeMovementDisableHandle != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
				buffer[1] = ("Reason", reason);
				ref(string, object) reference = ref buffer[2];
				UeVehicleMovementTickManageComponent? ueMovementMgrComp = UeMovementMgrComp;
				reference = ("DisableInfo", (ueMovementMgrComp != null) ? ((EntityComponent)ueMovementMgrComp).DumpDisableInfo() : null);
				instance.Info((ELogModule)246, (ELogAuthor)73, "关闭移动组件Tick时已经有人Disable了, 保持不变", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				UeMovementDisableHandle = ((EntityComponent)UeMovementMgrComp).Disable(reason);
			}
		}
	}

	protected virtual void UpdateUeMovementDisableState(float delta)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (!AutoUpdateUeMovementTickState || IsSummoningPerform)
		{
			return;
		}
		if (UeMovementDisableHandle != 0)
		{
			if (IsMoving)
			{
				EnableUeMovementTick("有速度自动启用移动组件Tick");
			}
		}
		else if (!IsMoving)
		{
			StopMoveContinuousTime += delta;
			if (!((double)(StopMoveContinuousTime - DisableUeMovementComponentAfterStopTime) < 0.0001))
			{
				StopMoveContinuousTime = 0f;
				SetForceSpeed((IVector)(object)Vector.ZeroVector);
				DisableUeMovementTick("无速度自动关闭移动组件Tick");
			}
		}
	}

	public bool CanMove()
	{
		if (CanMoveFromInputInternal)
		{
			return CanMoveWithDistanceInternal;
		}
		return false;
	}

	public int GetMovingSplineId()
	{
		return VehiclePathMoveController.Instance.GetMovingSplineId(((EntityComponent)this).Entity);
	}

	public virtual void MoveAlongPath(IMoveVehicleConfig config)
	{
		VehiclePathMoveTask mainTask = VehiclePathMoveController.Instance.CreateMoveTaskFromSplineId(((EntityComponent)this).Entity, config.SplineId);
		VehiclePathMoveTask vehiclePathMoveTask = mainTask;
		if (vehiclePathMoveTask == null || !vehiclePathMoveTask.IsValid())
		{
			return;
		}
		int index = ((config.StartFromNearest == true) ? FindNearestNextPoint(mainTask.CurveInfo.SplineCurve) : 0);
		mainTask.JumpToPoint(index);
		if (config.ForceToFirstPoint == true)
		{
			VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
			DebugCurve = mainTask.CurveInfo?.SplineCurve;
			return;
		}
		mainTask.GetTransformAtSplineIndex(index, TmpTrans);
		IContinuesVariableSpeedMovementSpline? splineConfig = mainTask.CurveInfo.SplineConfig;
		float num = ((float?)((splineConfig != null) ? splineConfig.TransitionSpeed : ((int?)null))) ?? (mainTask.CurveInfo.SplineCurve.GetSplineLength() / mainTask.CurveInfo.TotalTime);
		VehiclePathMoveTask vehiclePathMoveTask2 = VehiclePathMoveController.Instance.CreateMoveToTask(((EntityComponent)this).Entity, TmpTrans, num);
		if (vehiclePathMoveTask2 == null || !vehiclePathMoveTask2.IsValid())
		{
			VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
			DebugCurve = mainTask.CurveInfo?.SplineCurve;
			return;
		}
		vehiclePathMoveTask2.CurveInfo.SplineId = -config.SplineId;
		vehiclePathMoveTask2.NeedSync = config.NeedSync ?? true;
		vehiclePathMoveTask2.SimulateRotation = config.SimulateRotation ?? true;
		vehiclePathMoveTask2.OnMoveEndHandle = (bool result) =>
		{
			if (!result)
			{
				config.OnMoveEndHandle?.Invoke(obj: false);
			}
			else
			{
				VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
				DebugCurve = mainTask.CurveInfo?.SplineCurve;
				config.OnArriveStartPointHandle?.Invoke(result);
			}
		};
		mainTask.NeedSync = config.NeedSync ?? true;
		mainTask.SimulateRotation = config.SimulateRotation ?? true;
		mainTask.KeepForward = config.KeepForward == true;
		mainTask.EnableDynamicGravity(config.DynamicGravity == true);
		mainTask.OnMoveEndHandle = (bool result) =>
		{
			config.OnMoveEndHandle?.Invoke(result);
			DebugCurve = null;
		};
		VehiclePathMoveController.Instance.AddSplineMoveTask(vehiclePathMoveTask2);
		DebugCurve = vehiclePathMoveTask2.CurveInfo?.SplineCurve;
	}

	public void StopMove()
	{
		VehiclePathMoveController.Instance.RemoveSplineMoveTask(((EntityComponent)this).Entity);
	}

	protected int FindNearestNextPoint(SplineCurve curve)
	{
		int result = 0;
		double num = double.MaxValue;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		for (int i = 0; i < curve.WorldPositionList.Count - 1; i++)
		{
			val.DeepCopy(curve.WorldPositionList[i]);
			val2.DeepCopy(curve.WorldPositionList[i + 1]);
			TmpVector.Set(val2.X, val2.Y, val2.Z);
			TmpVector.SubtractionEqual(val);
			double num2 = TmpVector.Size();
			TmpVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			TmpVector2.SubtractionEqual(val2);
			if (TmpVector.DotProduct(TmpVector2) > 0.0)
			{
				continue;
			}
			TmpVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			TmpVector2.SubtractionEqual(val);
			if (!(TmpVector.DotProduct(TmpVector2) < 0.0) && !(TmpVector.DotProduct(ActorComp.ActorForwardProxy) < 0.0))
			{
				TmpVector.CrossProduct(TmpVector2, TmpVector);
				double num3 = TmpVector.Size() / num2;
				if (num3 < num)
				{
					num = num3;
					result = i + 1;
				}
			}
		}
		return result;
	}

	public void DrawDebugCurve()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (DebugCurve == null)
		{
			return;
		}
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
		if (((capsuleComponent != null) ? new bool?(((USceneComponent)capsuleComponent).bKuroMoveDebugLog) : ((bool?)null)) == true)
		{
			float splineLength = DebugCurve.GetSplineLength();
			float num = splineLength / 100f;
			for (float num2 = 0f; num2 < splineLength; num2 += num)
			{
				DebugCurve.GetTransformAtDistanceAlongSpline(num2, (ESplineCoordinateSpace)1, TmpTrans);
				UKismetSystemLibrary.D_DrawDebugPoint((UObject)(object)ActorComp.Actor, TmpTrans.GetLocation().ToUeVector(false), 10f, splineDebugColor, 0.1f);
			}
		}
	}

	protected virtual void SetInputOrder()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		((APawn)ActorComp.Actor).AddMovementInput(ActorComp.InputDirect, 1f, false);
	}

	public EMotorSubState GetMotorSubState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (VehicleMovement == null)
		{
			return (EMotorSubState)0;
		}
		return VehicleMovement.MotorSubState;
	}

	public virtual void SetMotorSubState(EMotorSubState subState, ESetMotorSubStateSource source)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		UKuroVehicleMovementComponent? vehicleMovement = VehicleMovement;
		if (vehicleMovement == null || vehicleMovement.MotorSubState != subState)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("Source", source);
			ref(string, object) reference = ref buffer[2];
			UKuroVehicleMovementComponent? vehicleMovement2 = VehicleMovement;
			reference = ("OldState", (vehicleMovement2 != null) ? new Nullable(vehicleMovement2.MotorSubState) : ((Nullable)null));
			buffer[3] = ("NewState", subState);
			instance.Info((ELogModule)311, (ELogAuthor)6, "SetMotorSubState", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (VehicleMovement != null)
		{
			VehicleMovement.SetMotorSubState(subState);
		}
	}

	public void SwitchAirMode()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		if (VehicleMovement == null)
		{
			return;
		}
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用翱翔"]))
		{
			if ((int)VehicleMovement.MotorSubState == 3)
			{
				VehicleMovement.SetMotorSubState((EMotorSubState)5);
			}
			else if ((int)VehicleMovement.MotorSubState == 5)
			{
				VehicleMovement.SetMotorSubState((EMotorSubState)3);
			}
		}
	}

	public void SmoothVehicleRotation(IRotator target, float speed, float deltaTimeSeconds, bool clearMeshRotationBuffer = false, string context = "Movement.SmoothCharacterRotation", bool influenceByTimeDilation = true)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Rotator actorRotationProxy = ActorComp.ActorRotationProxy;
		if (actorRotationProxy.Equals2(target, 0.0001f))
		{
			return;
		}
		TmpRotator.DeepCopy(target);
		float interpSpeed = (influenceByTimeDilation ? SpeedScaled(speed) : speed) * TurnRate;
		InterpRotator(actorRotationProxy, TmpRotator, deltaTimeSeconds, interpSpeed, TmpRotator);
		if (((EntityComponent)this).Entity.GetTickInterval() > 1)
		{
			VehicleAnimationComponent? animComp = AnimComp;
			if (animComp != null && ((EntityComponent)animComp).Valid && ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f))
			{
				FTransformDouble meshTransform = AnimComp.GetMeshTransform();
				ActorComp.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), context, ESetRotationPriority.Movement, clearMeshRotationBuffer);
				AnimComp.SetModelBuffer(meshTransform, deltaTimeSeconds * 1000f * CharacterModel.Instance.InverseSelfCenteredTimeDilation);
				return;
			}
		}
		ActorComp.SetActorRotationWithPriority(TmpRotator.ToUeRotator(), context, ESetRotationPriority.Movement, clearMeshRotationBuffer);
	}

	public void InterpRotator(Rotator from, Rotator to, float deltaTimeSeconds, float interpSpeed, Rotator res)
	{
		if (IsStandardGravity)
		{
			MathUtils.Instance.RotatorInterpConstantTo(from, to, deltaTimeSeconds, interpSpeed, res);
		}
		else
		{
			GravityUtils.Instance.RotatorInterpConstantToForActor(ActorComp, from, to, deltaTimeSeconds, interpSpeed, res);
		}
	}

	public void ResetGravityScale()
	{
		VehicleMovement.GravityScale = DefaultGravityScale;
	}

	protected void InitTraceInfo()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (SphereTrace == null)
		{
			SphereTrace = new UTraceSphereElement();
			((UTraceBaseElement)SphereTrace).WorldContextObject = (UObject)(object)ActorComp.Owner;
			((UTraceBaseElement)SphereTrace).bIsSingle = true;
			((UTraceBaseElement)SphereTrace).bIgnoreSelf = true;
			((UTraceBaseElement)SphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
	}

	public float GetHeightAboveGround(float heightDetect = 500f)
	{
		if (CharHeightAboveGroundDetectHeight >= heightDetect)
		{
			return CharHeightAboveGround;
		}
		InitTraceInfo();
		CharHeightAboveGroundDetectHeight = heightDetect;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)actorLocationProxy);
		TmpVector.DeepCopy(actorLocationProxy);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector, 0f - heightDetect);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)SphereTrace, (IVector)(object)TmpVector);
		SphereTrace.Radius = ActorComp.ScaledRadius;
		bool flag = TraceElementCommon.Instance.SphereTrace(SphereTrace, "VehicleMoveComponent_GetHeightAboveGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)SphereTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			CharHeightAboveGround = hitResult.TimeArray.Get(0) * heightDetect;
		}
		else
		{
			CharHeightAboveGround = heightDetect;
		}
		return CharHeightAboveGround;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleMoveComponent vehicleMoveComponent = (VehicleMoveComponent)(object)componentTemplate;
		if (vehicleMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (vehicleMoveComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (vehicleMoveComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (vehicleMoveComponent.AudioComp == null)
		{
			AudioComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioComp), "AudioComp"))
		{
			return false;
		}
		if (vehicleMoveComponent.UeMovementMgrComp == null)
		{
			UeMovementMgrComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UeMovementMgrComp), "UeMovementMgrComp"))
		{
			return false;
		}
		if (vehicleMoveComponent.VehicleMovement == null)
		{
			VehicleMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMovement), "VehicleMovement"))
		{
			return false;
		}
		UeMovementDisableHandle = vehicleMoveComponent.UeMovementDisableHandle;
		AutoUpdateUeMovementTickState = vehicleMoveComponent.AutoUpdateUeMovementTickState;
		IsMoving = vehicleMoveComponent.IsMoving;
		HasMoveInput = vehicleMoveComponent.HasMoveInput;
		IsSpecialMove = vehicleMoveComponent.IsSpecialMove;
		IsMovePath = vehicleMoveComponent.IsMovePath;
		DeltaTimeSeconds = vehicleMoveComponent.DeltaTimeSeconds;
		IsStopInternal = vehicleMoveComponent.IsStopInternal;
		if (vehicleMoveComponent.ForceSpeed == null)
		{
			ForceSpeed = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForceSpeed), "ForceSpeed"))
		{
			return false;
		}
		if (vehicleMoveComponent.SphereTrace == null)
		{
			SphereTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SphereTrace), "SphereTrace"))
		{
			return false;
		}
		CharHeightAboveGround = vehicleMoveComponent.CharHeightAboveGround;
		CharHeightAboveGroundDetectHeight = vehicleMoveComponent.CharHeightAboveGroundDetectHeight;
		CharHeightAboveWater = vehicleMoveComponent.CharHeightAboveWater;
		CharHeightAboveWaterDetectHeight = vehicleMoveComponent.CharHeightAboveWaterDetectHeight;
		Speed = vehicleMoveComponent.Speed;
		AimYawRate = vehicleMoveComponent.AimYawRate;
		if (vehicleMoveComponent.Acceleration == null)
		{
			Acceleration = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Acceleration), "Acceleration"))
		{
			return false;
		}
		PreviousAimYaw = vehicleMoveComponent.PreviousAimYaw;
		if (vehicleMoveComponent.PreviousVelocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PreviousVelocity), "PreviousVelocity"))
		{
			return false;
		}
		TurnRate = vehicleMoveComponent.TurnRate;
		CanMoveWithDistanceInternal = vehicleMoveComponent.CanMoveWithDistanceInternal;
		CanMoveFromInputInternal = vehicleMoveComponent.CanMoveFromInputInternal;
		AdditiveTurnYaw = vehicleMoveComponent.AdditiveTurnYaw;
		AdditiveTurnYawCache = vehicleMoveComponent.AdditiveTurnYawCache;
		AdditiveTurnDuration = vehicleMoveComponent.AdditiveTurnDuration;
		AdditiveTurnElapsedTime = vehicleMoveComponent.AdditiveTurnElapsedTime;
		CannotResponseInputCount = vehicleMoveComponent.CannotResponseInputCount;
		if (vehicleMoveComponent.CanResponseInputTasks != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CanResponseInputTasks), "CanResponseInputTasks"))
		{
			return false;
		}
		if (vehicleMoveComponent.GravityDirectInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityDirectInternal), "GravityDirectInternal"))
		{
			return false;
		}
		if (vehicleMoveComponent.GravityUpInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GravityUpInternal), "GravityUpInternal"))
		{
			return false;
		}
		IsStandardGravityInternal = vehicleMoveComponent.IsStandardGravityInternal;
		if (vehicleMoveComponent.DebugCurve == null)
		{
			DebugCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugCurve), "DebugCurve"))
		{
			return false;
		}
		IsSummoningPerform = vehicleMoveComponent.IsSummoningPerform;
		if ((UnrealScriptStructProxy)(object)vehicleMoveComponent.CreatureProperty == (UnrealScriptStructProxy)null)
		{
			CreatureProperty = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureProperty), "CreatureProperty"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpVector == null)
		{
			TmpVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpVector2 == null)
		{
			TmpVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpRotator == null)
		{
			TmpRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpTrans == null)
		{
			TmpTrans = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTrans), "TmpTrans"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpQuat == null)
		{
			TmpQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (vehicleMoveComponent.TmpQuat2 == null)
		{
			TmpQuat2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		DefaultGravityScale = vehicleMoveComponent.DefaultGravityScale;
		StopMoveContinuousTime = vehicleMoveComponent.StopMoveContinuousTime;
		return true;
	}

	static VehicleMoveComponent()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
	}
}
