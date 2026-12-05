using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.World.Define;
using UnrealEngine;
using UnrealEngine.Extension;

public class VehiclePerformComponent : BaseVehiclePerformComponent
{
	public VehicleActorComponent? ActorComp;

	protected VehicleAnimationComponent? AnimComp;

	protected VehicleMoveComponent? MoveComp;

	protected BaseTagComponent? TagComp;

	public bool IsBeingImpacted;

	public Vector ImpactedVelocity = Vector.Create();

	public FHitResult? CacheImpactHitResult;

	private int LastImpactFrame;

	public Vector CollisionVelocity = Vector.Create();

	public bool HasRoleAndCtrlByMe;

	public bool IsHidePassenger;

	public Rotator LastActorRotation = Rotator.Create();

	protected List<ITagTask>? VehicleTagListeners;

	private Dictionary<int, int>? DisableActorHandleMap;

	private double NextCameraShakeTime;

	public Vector? ActorLocationProxy => ActorComp?.ActorLocationProxy;

	public Rotator? ActorRotationProxy => ActorComp?.ActorRotationProxy;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		HasRoleAndCtrlByMe = false;
		if (ActorComp?.Owner is TsBaseVehicle tsBaseVehicle && ((UnrealObject)tsBaseVehicle).IsValid())
		{
			((UPrimitiveComponent)((ACharacter)tsBaseVehicle).CapsuleComponent).OnComponentHit.Add((Action<UPrimitiveComponent, AActor, UPrimitiveComponent, FVector, FHitResult>)OnEnterHitCollision);
		}
		if (!InitVehicleConfig())
		{
			return false;
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		UpdateRotYawSpeed(delta);
		if (Time.Instance.Frame != LastImpactFrame)
		{
			VehicleActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsMoveAutonomousProxy)
			{
				IsBeingImpacted = false;
			}
		}
	}

	protected override BP_VehicleConfig_C? LoadVehicleConfigAsset()
	{
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null)
		{
			UKuroVehicleMovementComponent vehicleMovementComponent = ((AKuroBaseVehicle)actorComp.Actor).VehicleMovementComponent;
			if (((vehicleMovementComponent != null) ? new bool?(((UnrealObject)vehicleMovementComponent).IsValid()) : ((bool?)null)) == true)
			{
				return base.LoadVehicleConfigAsset();
			}
		}
		return null;
	}

	public override void Enter(Entity entity, int seat, bool byChangeRole = false)
	{
		base.Enter(entity, seat, byChangeRole);
		foreach (VehiclePassengerInfo value in PassengerInfoMap.Values)
		{
			if (value.IsDriver && value.IsRolePassenger())
			{
				if (((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
				{
					UKuroGameBudgetAllocatorCSharpInterface.MarkActorInFighting(ref ((TsGameBudgetGroupConfig)GameBudgetAllocatorConfigCreator.Instance.TsNormalEntityGroupConfig).GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, true);
				}
				break;
			}
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && component.IsRoleAndCtrlByMe)
		{
			AddVehicleTagListeners();
		}
	}

	public override void Leave(Entity entity, ELeaveVehicleType type = ELeaveVehicleType.Launch, bool byChangeRole = false)
	{
		base.Leave(entity, type, byChangeRole);
		bool flag = false;
		foreach (VehiclePassengerInfo value in PassengerInfoMap.Values)
		{
			if (value.IsDriver && value.IsRolePassenger())
			{
				flag = true;
				break;
			}
		}
		if (!flag && ((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
		{
			UKuroGameBudgetAllocatorCSharpInterface.MarkActorInFighting(ref ((TsGameBudgetGroupConfig)GameBudgetAllocatorConfigCreator.Instance.TsNormalEntityGroupConfig).GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, false);
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		if (component != null && component.IsRoleAndCtrlByMe)
		{
			RemoveVehicleTagListeners();
		}
		((EntityComponent)this).Entity.GetComponent<VehicleGravityComponent>()?.OnPassengerLeave(entity);
	}

	public virtual bool CheckIfCanLeave()
	{
		return true;
	}

	public virtual bool CheckIfCanSprint()
	{
		return true;
	}

	public virtual bool CheckIfCanRiderSharing()
	{
		if (VehicleModel.Instance.IsReadyRiderSharing)
		{
			return !VehicleModel.Instance.IsForbidRiderSharing;
		}
		return false;
	}

	public virtual void AddVehicleTagListeners()
	{
	}

	public virtual void RemoveVehicleTagListeners()
	{
	}

	public void RefreshRideSharingSkillState()
	{
		EventSystem.Instance.Emit(EEventName.OnVehicleSkillEnableChanged, CheckIfCanRiderSharing(), EInputAction.技能1);
	}

	protected override void EnterVehiclePerform(VehiclePassengerInfo info)
	{
		if (info.IsRolePassenger(control: true))
		{
			HasRoleAndCtrlByMe = true;
			IgnorePlatformCollisionToCamera(ignore: true);
		}
		if (IsHidePassenger && info.PassengerEntity != null)
		{
			SetPassengerVisible(info.PassengerEntity, visible: false);
		}
	}

	protected override void LeaveVehiclePerform(VehiclePassengerInfo info)
	{
		if (info.IsRolePassenger(control: true))
		{
			HasRoleAndCtrlByMe = false;
			IgnorePlatformCollisionToCamera(ignore: false);
		}
		if (IsHidePassenger && info.PassengerEntity != null)
		{
			SetPassengerVisible(info.PassengerEntity, visible: true);
		}
	}

	private void SetPassengerVisible(Entity entity, bool visible)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		int id = ((ObjectBase)entity).Id;
		if (visible)
		{
			int? num = DisableActorHandleMap?.GetValueOrDefault(id);
			if (num.HasValue)
			{
				component.EnableActor(num.Value);
				DisableActorHandleMap.Remove(id);
			}
		}
		else
		{
			if (DisableActorHandleMap == null)
			{
				DisableActorHandleMap = new Dictionary<int, int>();
			}
			int value = component.DisableActor("SetPassengerVisible");
			DisableActorHandleMap[id] = value;
		}
	}

	protected void IgnorePlatformCollisionToCamera(bool ignore)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorComp?.Actor.PlatformActor;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass()));
		UStaticMeshComponent val2 = (UStaticMeshComponent)(object)((componentByClass is UStaticMeshComponent) ? componentByClass : null);
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			if (ignore)
			{
				((UPrimitiveComponent)val2).SetCollisionResponseToChannel(KuroCollisionChannel.Camera, (ECollisionResponse)0);
			}
			else
			{
				((UPrimitiveComponent)val2).SetCollisionResponseToChannel(KuroCollisionChannel.Camera, (ECollisionResponse)2);
			}
		}
	}

	protected virtual void OnEnterHitCollision(UPrimitiveComponent? hitComp, AActor? otherActor, UPrimitiveComponent? otherComp, FVector normalImpulse, FHitResult hitResult)
	{
		CacheImpact(hitResult);
		OnHit(hitResult);
		MoveComp?.EnableUeMovementTick("载具受到碰撞");
	}

	public virtual bool CheckCanPerformHit()
	{
		return true;
	}

	public virtual void OnBulletHit(HitInformation hitData, BulletInfo bulletInfo)
	{
	}

	public override void GetVehicleVelocity(Vector output)
	{
		if (ActorComp != null)
		{
			output.DeepCopy(ActorComp.ActorVelocityProxy);
		}
	}

	public void UpdateRotYawSpeed(float delta)
	{
		float yaw = LastActorRotation.Yaw;
		float yaw2 = ActorComp.ActorRotationProxy.Yaw;
		ActorComp.SimulatedRotYawSpeed = MathUtils.Instance.WrapAngle(yaw2 - yaw) / (delta * 0.001f);
		LastActorRotation.DeepCopy(ActorComp.ActorRotationProxy);
	}

	protected void CacheImpact(FHitResult hitResult)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsMoveAutonomousProxy)
		{
			LastImpactFrame = Time.Instance.Frame;
			IsBeingImpacted = true;
			Vector impactedVelocity = ImpactedVelocity;
			FVector velocity = ((UMovementComponent)MoveComp.VehicleMovement).Velocity;
			impactedVelocity.FromUeVector(ref velocity);
			CacheImpactHitResult = hitResult;
		}
	}

	public void SimulatedImpactInfo(float velocityX, float velocityY, float velocityZ, float normalX, float normalY, float normalZ)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		if ((UnrealScriptStructProxy)(object)CacheImpactHitResult == (UnrealScriptStructProxy)null)
		{
			CacheImpactHitResult = new FHitResult();
		}
		CacheImpactHitResult.Normal = new FVector_NetQuantizeNormal(normalX, normalY, normalZ);
		ImpactedVelocity.Set((double)velocityX, (double)velocityY, (double)velocityZ);
	}

	protected virtual void OnHit(FHitResult hitResult)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigInternal?.Asset == null)
		{
			return;
		}
		Entity? driver = Driver;
		if (driver == null || driver.GetComponent<CharacterActorComponent>()?.IsRoleAndCtrlByMe != true || Time.Instance.NowSeconds <= NextCameraShakeTime)
		{
			return;
		}
		Vector tmpVector = TmpVector1;
		FVector velocity = ((UMovementComponent)MoveComp.VehicleMovement).Velocity;
		tmpVector.FromUeVector(ref velocity);
		Vector tmpVector2 = TmpVector2;
		FVector_NetQuantizeNormal normal = hitResult.Normal;
		tmpVector2.FromUeVector(ref normal);
		double num = 0.0 - TmpVector1.DotProduct(TmpVector2);
		if (!(num < 100.0))
		{
			ActorComp.ActorQuatProxy.UnRotateVector(TmpVector2, TmpVector1);
			double num2 = Math.Abs(TmpVector1.Z) * num;
			double num3 = TmpVector1.Size2D() * num;
			bool flag = false;
			BaseTagComponent? tagComp = TagComp;
			bool flag2;
			if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.第一人称"]))
			{
				flag2 = ((!(num3 >= num2)) ? (ChooseCameraShake(ConfigInternal.Asset.撞击震屏Z_第一人称, num2) || ChooseCameraShake(ConfigInternal.Asset.撞击震屏_第一人称, num3)) : (ChooseCameraShake(ConfigInternal.Asset.撞击震屏_第一人称, num3) || ChooseCameraShake(ConfigInternal.Asset.撞击震屏Z_第一人称, num2)));
			}
			else
			{
				flag2 = ((!(num3 >= num2)) ? (ChooseCameraShake(ConfigInternal.Asset.撞击震屏Z, num2) || ChooseCameraShake(ConfigInternal.Asset.撞击震屏, num3)) : (ChooseCameraShake(ConfigInternal.Asset.撞击震屏, num3) || ChooseCameraShake(ConfigInternal.Asset.撞击震屏Z, num2)));
			}
			if (flag2)
			{
				NextCameraShakeTime = Time.Instance.NowSeconds + (double)ConfigInternal.Asset.震屏CD;
			}
		}
	}

	protected bool ChooseCameraShake(TArray<SFloatThresholdAndCameraShake>? shakeConfigs, double speed)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (shakeConfigs == null)
		{
			return false;
		}
		int num = shakeConfigs.Num();
		for (int i = 0; i < num; i++)
		{
			SFloatThresholdAndCameraShake sFloatThresholdAndCameraShake = shakeConfigs.Get(i);
			if (speed < (double)sFloatThresholdAndCameraShake.Threshold)
			{
				if (sFloatThresholdAndCameraShake.CameraShakeAndForceFeedback != TSubclassOf<BP_CameraShakeAndForceFeedback_C>.op_Implicit((UClass)null))
				{
					CameraController.Instance.PlayCameraShake(TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(sFloatThresholdAndCameraShake.CameraShakeAndForceFeedback.Get())), null, null, null, playForceFeedback: true);
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehiclePerformComponent vehiclePerformComponent = (VehiclePerformComponent)(object)componentTemplate;
		if (vehiclePerformComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (vehiclePerformComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (vehiclePerformComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (vehiclePerformComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		IsBeingImpacted = vehiclePerformComponent.IsBeingImpacted;
		if (vehiclePerformComponent.ImpactedVelocity == null)
		{
			ImpactedVelocity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ImpactedVelocity), "ImpactedVelocity"))
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)vehiclePerformComponent.CacheImpactHitResult == (UnrealScriptStructProxy)null)
		{
			CacheImpactHitResult = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheImpactHitResult), "CacheImpactHitResult"))
		{
			return false;
		}
		LastImpactFrame = vehiclePerformComponent.LastImpactFrame;
		if (vehiclePerformComponent.CollisionVelocity == null)
		{
			CollisionVelocity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CollisionVelocity), "CollisionVelocity"))
		{
			return false;
		}
		HasRoleAndCtrlByMe = vehiclePerformComponent.HasRoleAndCtrlByMe;
		IsHidePassenger = vehiclePerformComponent.IsHidePassenger;
		if (vehiclePerformComponent.LastActorRotation == null)
		{
			LastActorRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastActorRotation), "LastActorRotation"))
		{
			return false;
		}
		if (vehiclePerformComponent.VehicleTagListeners == null)
		{
			VehicleTagListeners = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleTagListeners), "VehicleTagListeners"))
		{
			return false;
		}
		if (vehiclePerformComponent.DisableActorHandleMap == null)
		{
			DisableActorHandleMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableActorHandleMap), "DisableActorHandleMap"))
		{
			return false;
		}
		NextCameraShakeTime = vehiclePerformComponent.NextCameraShakeTime;
		return true;
	}
}
