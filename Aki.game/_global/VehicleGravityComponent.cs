using System;
using UnrealEngine;

public class VehicleGravityComponent : BaseGravityComponent
{
	private VehicleMoveComponent? VehicleMoveComp;

	private BaseVehiclePerformComponent? PerformComp;

	public bool NeedResetPassengerGravity;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		VehicleMoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		if (VehicleMoveComp == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)4, "[VehicleGravityComponent] VehicleMoveComponent not found", default(ReadOnlySpan<(string, object)>));
		}
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		InitGravityDirect();
		return true;
	}

	protected override bool OnEnd()
	{
		VehicleMoveComp = null;
		PerformComp = null;
		NeedResetPassengerGravity = false;
		return base.OnEnd();
	}

	protected override void ApplyGravityToMoveComp(Vector direction, bool clearGround = true, float overrideSmoothTime = -1f, bool withoutRotate = false, bool clearInput = true)
	{
		if (VehicleMoveComp != null)
		{
			if (withoutRotate)
			{
				VehicleMoveComp.SetGravityDirectWithoutRotate((IVector)(object)direction);
			}
			else
			{
				VehicleMoveComp.SetGravityDirect((IVector)(object)direction, overrideSmoothTime);
			}
		}
	}

	public void OnPassengerLeave(Entity entity)
	{
		if (NeedResetPassengerGravity)
		{
			BaseGravityComponent component = entity.GetComponent<BaseGravityComponent>();
			int? activePriority = GetActivePriority();
			if (activePriority.HasValue && activePriority > 0)
			{
				component?.StopGravityByPriority(activePriority.Value);
			}
		}
	}

	public void SetGravityDirectForVehicle(int priority, IVector gravity, bool needResetPassengerGravity = false, float overrideSmoothTime = -1f, bool withoutRotate = false)
	{
		NeedResetPassengerGravity = needResetPassengerGravity;
		SetGravityByPriority(priority, gravity, clearGround: true, overrideSmoothTime, withoutRotate);
		SyncPassengerGravity(gravity, priority);
	}

	public void StopGravityDirectForVehicle(int priority)
	{
		NeedResetPassengerGravity = false;
		StopGravityByPriority(priority);
		SyncPassengerGravityStop(priority);
	}

	private void SyncPassengerGravity(IVector gravity, int priority)
	{
		if (PerformComp == null)
		{
			return;
		}
		foreach (VehiclePassengerInfo value in PerformComp.PassengerInfoMap.Values)
		{
			Entity? passengerEntity = value.PassengerEntity;
			((passengerEntity != null) ? passengerEntity.GetComponent<BaseGravityComponent>() : null)?.SetGravityByPriority(priority, gravity, clearGround: true, -1f, withoutRotate: true);
		}
	}

	private void SyncPassengerGravityStop(int priority)
	{
		if (PerformComp == null)
		{
			return;
		}
		foreach (VehiclePassengerInfo value in PerformComp.PassengerInfoMap.Values)
		{
			Entity? passengerEntity = value.PassengerEntity;
			((passengerEntity != null) ? passengerEntity.GetComponent<BaseGravityComponent>() : null)?.StopGravityByPriority(priority, clearGround: true, -1f, withoutRotate: true);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleGravityComponent vehicleGravityComponent = (VehicleGravityComponent)(object)componentTemplate;
		if (vehicleGravityComponent.VehicleMoveComp == null)
		{
			VehicleMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMoveComp), "VehicleMoveComp"))
		{
			return false;
		}
		if (vehicleGravityComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		NeedResetPassengerGravity = vehicleGravityComponent.NeedResetPassengerGravity;
		return true;
	}
}
