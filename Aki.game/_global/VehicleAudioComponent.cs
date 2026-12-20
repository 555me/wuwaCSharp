using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class VehicleAudioComponent : BaseAudioComponent
{
	protected new VehicleActorComponent? ActorComp => base.ActorComp as VehicleActorComponent;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnInit()
	{
		base.OnInit();
		base.ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<VehicleActorComponent>();
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		return true;
	}

	protected override bool OnClear()
	{
		if (EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered))
		{
			EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		}
		if (EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved))
		{
			EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		}
		return ((EntityComponent)this).OnClear();
	}

	protected override bool OnStart()
	{
		base.OnStart();
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || ActorComp.Owner == null)
		{
			return false;
		}
		InitVehicleAudioPlayPriority();
		return true;
	}

	private void InitVehicleAudioPlayPriority()
	{
	}

	public virtual void UpdateVehicleMoveSound(float speed, AActor owner)
	{
	}

	protected virtual void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
	}

	protected virtual void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
	}
}
