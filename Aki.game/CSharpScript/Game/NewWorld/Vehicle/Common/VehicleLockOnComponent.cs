using System;

namespace CSharpScript.Game.NewWorld.Vehicle.Common;

public class VehicleLockOnComponent : BaseLockOnComponent
{
	private const int VEHICLE_SKILLTARGET_LOCKON_ID = 6;

	private const float VEHICLE_CLEAN_TARGET_SPEED_THRESHOLD = 420f;

	[StaticVariableRuleIgnore]
	private readonly Stat StatTickMoveDir = Stat.Create("VehicleLockOnComponent.StatTickMoveDir", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat StatTickCurrentInfo = Stat.Create("VehicleLockOnComponent.StatTickCurrentInfo", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat StatCheck = Stat.Create("VehicleLockOnComponent.StatCheck", "", "");

	private VehicleActorComponent? ActorComp;

	private VehicleInputComponent? InputComp;

	private VehicleMoveComponent? MoveComp;

	private readonly Vector MoveDirCache = Vector.Create();

	public override Type[] Dependencies => new Type[1] { typeof(VehicleActorComponent) };

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		base.OnStart();
		IsLookAt = false;
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		CreatureComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		InputComp = ((EntityComponent)this).Entity.GetComponent<VehicleInputComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		SetLockOnConfig(6, 0);
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickMoveDir();
		TickCurrentInfo();
		Check(delta);
		base.OnTick(delta);
	}

	private void TickCurrentInfo()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (!IsHardLock && !IsLookAt)
		{
			LockOnInfo? getCurrentInfo = GetCurrentInfo;
			if (getCurrentInfo != null && getCurrentInfo.EntityHandle?.Valid == true && CurSoftLockConfig.HasValue && (IsEntityContainsDisableSoftLockTag(GetCurrentInfo.EntityHandle) || CannotBeDetected(CurSoftLockConfig.Value, GetCurrentInfo.EntityHandle, ((Entity)GetCurrentInfo.EntityHandle.Entity).GetComponent<BaseActorComponent>().ActorLocationProxy)))
			{
				SetCurrentInfo(null);
				SetShowTarget(null);
			}
		}
	}

	private void TickMoveDir()
	{
		if (!(EntityComponent)(object)InputComp)
		{
			return;
		}
		Vector moveDirectionCache = InputComp.GetMoveDirectionCache();
		if (InputComp.GetCameraInput().Item1 != 0f || !MoveDirCache.Equals(moveDirectionCache, 1E-08))
		{
			MoveDirCache.Set(moveDirectionCache.X, moveDirectionCache.Y, 0.0);
			InputDirect.DeepCopy(ActorComp.InputDirectProxy);
			Vector moveDirCache = MoveDirCache;
			if (moveDirCache == null || !moveDirCache.IsNearlyZero(1E-08))
			{
				HasChangeInput = true;
				return;
			}
		}
		if (SpeedUpCleanTarget())
		{
			HasChangeInput = true;
		}
	}

	public bool SpeedUpCleanTarget()
	{
		VehicleMoveComponent? moveComp = MoveComp;
		if (moveComp != null && ((EntityComponent)moveComp).Valid && MoveComp.Speed > 420f && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			return true;
		}
		return false;
	}

	protected override int GetSelfCamp()
	{
		if (ActorComp.Owner is TsBaseVehicle)
		{
			BaseVehiclePerformComponent component = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
			if (component?.Driver != null && component.Driver.GetComponent<BaseActorComponent>()?.Owner is TsBaseCharacter tsBaseCharacter)
			{
				return (int)tsBaseCharacter.Camp;
			}
		}
		return -1;
	}

	protected override void SetAndShowTarget(LockOnInfo? bestInfo, bool showTarget)
	{
		SetCurrentInfo(bestInfo);
		if (bestInfo != null && bestInfo.EntityHandle?.Valid == true)
		{
			LockOnDebug.SetDebugArrow(bestInfo, EColorType.Green);
		}
		if (showTarget)
		{
			SetShowTargetBySkill(GetCurrentTarget(), GetCurrentTargetSocketName());
		}
	}

	private bool SetShowTargetBySkill(EntityHandle? target, string socketName = "")
	{
		if (IsHardLock)
		{
			return false;
		}
		if (target == null || !target.Valid || !((Entity)target.Entity).Active)
		{
			return SetShowTarget(null);
		}
		return SetShowTarget(target, socketName);
	}

	public override bool SetShowTarget(EntityHandle? target, string socketName = "", bool isHardLock = false)
	{
		if (ShowTarget == target && ShowTargetSocket == socketName)
		{
			return true;
		}
		ShowTargetSetTime = Time.Instance.WorldTime;
		ShowTargetInternal = target;
		ShowTargetSocketInternal = socketName;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleLockOnComponent vehicleLockOnComponent = (VehicleLockOnComponent)(object)componentTemplate;
		if (vehicleLockOnComponent.StatTickMoveDir != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatTickMoveDir), "StatTickMoveDir"))
		{
			return false;
		}
		if (vehicleLockOnComponent.StatTickCurrentInfo != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatTickCurrentInfo), "StatTickCurrentInfo"))
		{
			return false;
		}
		if (vehicleLockOnComponent.StatCheck != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StatCheck), "StatCheck"))
		{
			return false;
		}
		if (vehicleLockOnComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (vehicleLockOnComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		if (vehicleLockOnComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (vehicleLockOnComponent.MoveDirCache != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveDirCache), "MoveDirCache"))
		{
			return false;
		}
		return true;
	}
}
