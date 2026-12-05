using CSharpScript.Game.Common.Event;

public class VehicleFrozenComponent : MonsterFrozenComponent
{
	protected BaseVehiclePerformComponent? VehiclePerformComponent;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		base.OnStart();
		AddEvent();
		VehiclePerformComponent = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		RemoveEvent();
		return true;
	}

	private void AddEvent()
	{
		if (!EventSystem.Instance.HasWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange))
		{
			EventSystem.Instance.AddWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		}
	}

	private void RemoveEvent()
	{
		if (EventSystem.Instance.HasWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange))
		{
			EventSystem.Instance.RemoveWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		}
	}

	private void OnVehicleDriverChange(Entity? preDriver, Entity? newDriver)
	{
		if (preDriver != null && EventSystem.Instance.HasWithTarget<bool>(preDriver, EEventName.CharAfterFrozenChange, OnFrozenChange))
		{
			EventSystem.Instance.RemoveWithTarget<bool>(preDriver, EEventName.CharAfterFrozenChange, OnFrozenChange);
		}
		if (newDriver != null && !EventSystem.Instance.HasWithTarget<bool>(newDriver, EEventName.CharAfterFrozenChange, OnFrozenChange))
		{
			EventSystem.Instance.AddWithTarget<bool>(newDriver, EEventName.CharAfterFrozenChange, OnFrozenChange);
		}
		RefreshFrozen();
	}

	protected override void RefreshFrozen()
	{
		if (FrozenLockSet.Count > 0)
		{
			SetFrozen(bFrozen: true);
			return;
		}
		Entity? obj = VehiclePerformComponent?.Driver;
		if (obj != null && obj.GetComponent<BaseFrozenComponent>()?.IsFrozen() == true)
		{
			SetFrozen(bFrozen: true);
		}
		else
		{
			SetFrozen(bFrozen: false);
		}
	}

	private void OnFrozenChange(bool _)
	{
		RefreshFrozen();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		if (((VehicleFrozenComponent)(object)componentTemplate).VehiclePerformComponent == null)
		{
			VehiclePerformComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComponent), "VehiclePerformComponent"))
		{
			return false;
		}
		return true;
	}
}
