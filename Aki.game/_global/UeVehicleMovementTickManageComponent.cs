using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UeVehicleMovementTickManageComponent : EntityComponent, IUeMovementComp
{
	private const float MIN_MODEL_BUFFER_TIME = 60f;

	private const string PROFILE_KEY = "UeMovementTickManager.RevertCheck";

	protected VehicleActorComponent? ActorComp;

	protected UKuroVehicleMovementComponent? VehicleMovement;

	protected VehicleAnimationComponent? AnimComp;

	protected BaseVehiclePerformComponent? VehiclePerformComp;

	protected VehicleMoveComponent? VehicleMoveComp;

	protected ActorDebugMovementComponent? DebugComp;

	protected readonly Vector CacheActorLocation = Vector.Create();

	protected readonly Rotator CacheActorRotator = Rotator.Create();

	protected bool SkipNextTraceRevertCheck;

	protected bool ForbiddenTickPoseInternal;

	public bool Frozen;

	public override Type[] Dependencies => new Type[1] { typeof(VehicleActorComponent) };

	public UeSkeletalTickManageComponent? SkelTickMgr { get; set; }

	protected bool ForbiddenTickPose
	{
		get
		{
			return ForbiddenTickPoseInternal;
		}
		set
		{
			if (ForbiddenTickPoseInternal != value)
			{
				ForbiddenTickPoseInternal = value;
				VehicleMovement.bForbiddenTickPose = value;
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedEntityBudgetTickEnableChangeInternal => true;

	protected override bool OnStart()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		VehicleMoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
		VehiclePerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		DebugComp = ((EntityComponent)this).Entity.GetComponent<ActorDebugMovementComponent>();
		SkelTickMgr = ((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>();
		UActorComponent componentByClass = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroVehicleMovementComponent.StaticClass()));
		VehicleMovement = (UKuroVehicleMovementComponent?)(object)((componentByClass is UKuroVehicleMovementComponent) ? componentByClass : null);
		if (VehicleMovement == null)
		{
			return false;
		}
		((UActorComponent)VehicleMovement).SetKuroOnlyTickOutside(true);
		((UActorComponent)VehicleMovement).SetComponentTickEnabled(false);
		UActorComponent componentByClass2 = ActorComp.Owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UCharacterMovementComponent.StaticClass()));
		UCharacterMovementComponent val = (UCharacterMovementComponent)(object)((componentByClass2 is UCharacterMovementComponent) ? componentByClass2 : null);
		if (val == null)
		{
			return false;
		}
		((UActorComponent)val).SetKuroOnlyTickOutside(true);
		((UActorComponent)val).SetComponentTickEnabled(false);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleportChangeLocation);
		ForbiddenTickPose = ((EntityComponent)this).Entity.GetTickInterval() > 1;
		UeMovementTickController.AddManager(this, 1);
		return true;
	}

	protected override bool OnEnd()
	{
		SkipNextTraceRevertCheck = false;
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleportChangeLocation);
		UeMovementTickController.DeleteManager(this, 1);
		return true;
	}

	protected override void OnDisable(string reason)
	{
		Log instance = Log.Instance;
		VehicleActorComponent? actorComp = ActorComp;
		object item;
		if (actorComp == null)
		{
			item = null;
		}
		else
		{
			TsBaseVehicle actor = actorComp.Actor;
			item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
		}
		(string, object) reference = ("Actor", item);
		instance.Info((ELogModule)86, (ELogAuthor)6, "OnDisableVehicleMove", new ReadOnlySpan<(string, object)>(in reference));
	}

	protected override void OnEnable()
	{
		Log instance = Log.Instance;
		VehicleActorComponent? actorComp = ActorComp;
		object item;
		if (actorComp == null)
		{
			item = null;
		}
		else
		{
			TsBaseVehicle actor = actorComp.Actor;
			item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
		}
		(string, object) reference = ("Actor", item);
		instance.Info((ELogModule)86, (ELogAuthor)6, "OnEnableVehicleMove", new ReadOnlySpan<(string, object)>(in reference));
		AnimComp?.ConsumeRootMotion();
	}

	public void PreProxyTick(float delta)
	{
		TickMovement(delta);
	}

	public void ProxyTick()
	{
	}

	public bool CanTickDefault()
	{
		return ((EntityComponent)this).Active;
	}

	public bool CanTickWithDistance()
	{
		if (VehicleMoveComp != null)
		{
			if (((EntityComponent)this).Active)
			{
				return VehicleMoveComp.CanMoveWithDistance;
			}
			return false;
		}
		return ((EntityComponent)this).Active;
	}

	protected void TickMovement(float delta)
	{
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		if (VehicleMovement == null)
		{
			return;
		}
		if (DebugComp != null)
		{
			DebugComp.MarkDebugRecord("移动组件更新前 ", null, noInspection: true);
		}
		foreach (VehiclePassengerInfo value in VehiclePerformComp.PassengerInfoMap.Values)
		{
			Entity? passengerEntity = value.PassengerEntity;
			((passengerEntity != null) ? passengerEntity.GetComponent<ActorDebugMovementComponent>() : null)?.MarkDebugRecord("载具移动组件更新前", null, noInspection: true);
		}
		float customTimeDilation = ActorComp.Owner.CustomTimeDilation;
		if (VehicleMoveComp.CanMove() && !VehicleMoveComp.IsSpecialMove)
		{
			bool flag = ((EntityComponent)this).Entity.GetTickInterval() > 1;
			ForbiddenTickPose = flag || Frozen;
			if (flag)
			{
				VehicleAnimationComponent? animComp = AnimComp;
				if (animComp != null && ((EntityComponent)animComp).Valid && ActorComp.Owner.WasRecentlyRenderedOnScreen(0.2f))
				{
					if (delta * customTimeDilation < 60f)
					{
						((UActorComponent)VehicleMovement).KuroTickComponentOutside(delta * 0.001f * customTimeDilation);
					}
					else
					{
						FTransformDouble meshTransform = AnimComp.GetMeshTransform();
						CacheActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
						CacheActorRotator.DeepCopy(ActorComp.ActorRotationProxy);
						((UActorComponent)VehicleMovement).KuroTickComponentOutside(delta * 0.001f * customTimeDilation);
						ActorComp.ResetAllCachedTime();
						if (!TraceRevertCheck())
						{
							ActorComp.SetActorLocationAndRotation(CacheActorLocation.ToUeVector(false), CacheActorRotator.ToUeRotator(), "UeMovement.Revert");
							return;
						}
						if (!CacheActorLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05) || !CacheActorRotator.Equals(ActorComp.ActorRotationProxy, 0.0001f))
						{
							AnimComp.SetModelBuffer(meshTransform, delta);
						}
					}
					goto IL_02d1;
				}
			}
			CacheActorLocation.DeepCopy(ActorComp.ActorLocationProxy);
			CacheActorRotator.DeepCopy(ActorComp.ActorRotationProxy);
			if (1 != 0)
			{
				float num = (flag ? delta : Time.Instance.DeltaTime);
				((UActorComponent)VehicleMovement).KuroTickComponentOutside(num * 0.001f * customTimeDilation);
			}
			else
			{
				((UActorComponent)VehicleMovement).KuroTickComponentOutside(0.016f);
			}
			ActorComp.ResetAllCachedTime();
			if (!TraceRevertCheck())
			{
				ActorComp.SetActorLocationAndRotation(CacheActorLocation.ToUeVector(false), CacheActorRotator.ToUeRotator(), "UeMovement.Revert");
				return;
			}
		}
		goto IL_02d1;
		IL_02d1:
		if (DebugComp != null)
		{
			DebugComp.MarkDebugRecord("移动组件更新后", null, noInspection: true);
		}
		foreach (VehiclePassengerInfo value2 in VehiclePerformComp.PassengerInfoMap.Values)
		{
			Entity? passengerEntity2 = value2.PassengerEntity;
			ActorDebugMovementComponent actorDebugMovementComponent = ((passengerEntity2 != null) ? passengerEntity2.GetComponent<ActorDebugMovementComponent>() : null);
			Entity? passengerEntity3 = value2.PassengerEntity;
			((passengerEntity3 != null) ? passengerEntity3.GetComponent<BaseActorComponent>() : null)?.ResetAllCachedTime();
			actorDebugMovementComponent?.MarkDebugRecord("载具移动组件更新后", null, noInspection: true);
		}
	}

	public override void OnEntityBudgetTickEnableChange(bool isEnable)
	{
	}

	protected void OnTeleportChangeLocation()
	{
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null && ((EntityComponent)actorComp).Valid)
		{
			SkipNextTraceRevertCheck = true;
		}
	}

	protected bool TraceRevertCheck()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Invalid comparison between Unknown and I4
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		if (SkipNextTraceRevertCheck)
		{
			SkipNextTraceRevertCheck = false;
			return true;
		}
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			BaseInfoComponent? baseInfo = actorComp.CreatureData.GetBaseInfo();
			if ((int)((baseInfo != null) ? baseInfo.Category.VehicleType : ((Nullable)null)).GetValueOrDefault() == 5)
			{
				VehicleActorComponent? actorComp2 = ActorComp;
				object obj;
				if (actorComp2 == null)
				{
					obj = null;
				}
				else
				{
					TsBaseVehicle actor = actorComp2.Actor;
					obj = ((actor != null) ? ((AKuroBaseVehicle)actor).VehicleMovementComponent : null);
				}
				UKuroVehicleMovementComponent val = (UKuroVehicleMovementComponent)obj;
				if (((val != null) ? val.WheelDisplayInfosObj : null) != null)
				{
					for (int num = val.WheelDisplayInfosObj.DisplayInfos.Num() - 1; num >= 0; num--)
					{
						FMotorWheelDisplayInfo val2 = val.WheelDisplayInfosObj.DisplayInfos.Get(num);
						if (float.IsNaN(val2.WheelSpeed) || float.IsNaN(val2.WheelAccel))
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("Index", num);
							buffer[1] = ("Speed", val2.WheelSpeed);
							buffer[2] = ("Accel", val2.WheelAccel);
							instance.Warn((ELogModule)246, (ELogAuthor)6, "Motor Error: Wheel", (ReadOnlySpan<(string, object)>)buffer);
							FMotorWheelDisplayInfo val3 = new FMotorWheelDisplayInfo();
							val3.WheelSpeed = 0f;
							val3.WheelAccel = 0f;
							val3.WheelLocation = val2.WheelLocation;
							val.WheelDisplayInfosObj.DisplayInfos.Set(num, ref val3);
						}
					}
				}
				if (CacheActorLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05))
				{
					return true;
				}
				UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
				((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
				actorTrace.Radius = 5f;
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)CacheActorLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)ActorComp.ActorLocationProxy);
				((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
				if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "UeMovementTickManager.RevertCheck", "UeMovementTickManager.RevertCheck"))
				{
					return true;
				}
				UKuroHitResult hitResult = ((UTraceBaseElement)actorTrace).HitResult;
				if (!hitResult.bBlockingHit)
				{
					return true;
				}
				for (int i = 0; i < hitResult.GetHitCount(); i++)
				{
					AActor val4 = hitResult.Actors.Get(i).Get();
					if (!(val4 is TsBaseCharacter) && !(val4 is TsBaseVehicle))
					{
						return false;
					}
				}
				return true;
			}
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		UeVehicleMovementTickManageComponent ueVehicleMovementTickManageComponent = (UeVehicleMovementTickManageComponent)(object)componentTemplate;
		if (ueVehicleMovementTickManageComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.VehicleMovement == null)
		{
			VehicleMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMovement), "VehicleMovement"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.VehiclePerformComp == null)
		{
			VehiclePerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComp), "VehiclePerformComp"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.VehicleMoveComp == null)
		{
			VehicleMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMoveComp), "VehicleMoveComp"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.DebugComp == null)
		{
			DebugComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugComp), "DebugComp"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.SkelTickMgr == null)
		{
			SkelTickMgr = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkelTickMgr), "SkelTickMgr"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.CacheActorLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheActorLocation), "CacheActorLocation"))
		{
			return false;
		}
		if (ueVehicleMovementTickManageComponent.CacheActorRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheActorRotator), "CacheActorRotator"))
		{
			return false;
		}
		SkipNextTraceRevertCheck = ueVehicleMovementTickManageComponent.SkipNextTraceRevertCheck;
		ForbiddenTickPoseInternal = ueVehicleMovementTickManageComponent.ForbiddenTickPoseInternal;
		Frozen = ueVehicleMovementTickManageComponent.Frozen;
		return true;
	}
}
