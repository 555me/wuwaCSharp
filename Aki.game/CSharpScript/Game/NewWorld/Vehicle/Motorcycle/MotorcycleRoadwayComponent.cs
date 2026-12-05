using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Transport;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleRoadwayComponent : EntityComponent
{
	private const string DISABLE_REASON = "OnVehicleBeenEntered";

	private static readonly int MotorRoadUnlimitedNitroTag = GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.无限氮气.路网"];

	private static readonly int MotorBanRoadUnlimitedNitroTag = GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.铺装路氮气禁用"];

	private int? DisableHandle;

	private bool DisableUnlimitedNitro;

	private UKuroTransportNetworkSubsystem? TransportSystemInner;

	private VehicleActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private bool IsOnNearestRoadway;

	private readonly Vector LastPosition = Vector.Create();

	private FVectorDouble NearestPosRef = new FVectorDouble();

	private readonly NearestRoadway NearestRoadway = new NearestRoadway();

	public UKuroTransportNetworkSubsystem TransportSystem
	{
		get
		{
			if (TransportSystemInner == null || !((UnrealObject)TransportSystemInner).IsValid())
			{
				TransportSystemInner = TransportNetworkController.Instance.GetTransportSystem();
			}
			return TransportSystemInner;
		}
	}

	public override Type[] Dependencies => new Type[2]
	{
		typeof(VehicleActorComponent),
		typeof(BaseTagComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		TagComp?.ListenForTagAddOrRemove(MotorBanRoadUnlimitedNitroTag, OnBanRoadUnlimitedNitroTagChange);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		return true;
	}

	protected override bool OnEnd()
	{
		ActorComp = null;
		TagComp?.RemoveTagAddOrRemoveListener(MotorBanRoadUnlimitedNitroTag, OnBanRoadUnlimitedNitroTagChange);
		TagComp = null;
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		return true;
	}

	protected override void OnTick(float delta)
	{
		OnTickNearestRoadway();
		CheckAddOrRemoveUnlimitedNitroTag();
	}

	private void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (info.IsDriver && (int)info.VehicleType == 5 && info.IsRolePassenger(control: true))
		{
			if (DisableHandle.HasValue)
			{
				((EntityComponent)this).Enable((int?)DisableHandle.Value, "OnVehicleBeenEntered");
			}
			DisableHandle = null;
		}
	}

	private void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (info.IsDriver && (int)info.VehicleType == 5 && info.IsRolePassenger(control: true))
		{
			DisableHandle = ((EntityComponent)this).Disable("OnVehicleBeenEntered");
		}
	}

	private void OnTickNearestRoadway()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null || LastPosition.Equals(ActorComp.ActorLocationProxy, 1.0))
		{
			return;
		}
		UKuroTransportNetworkSubsystem transportSystem = TransportSystem;
		if (transportSystem != null && ((UnrealObject)transportSystem).IsValid())
		{
			LastPosition.DeepCopy(ActorComp.ActorLocationProxy);
			float num = 0f;
			float num2 = 0f;
			UKuroRoadway val = transportSystem.D_GetNearestRoadwayAtWorldPosition(LastPosition.ToUeVector(false), ref NearestPosRef, ref num, ref num2, true, 3001);
			Nullable nearestPos = null;
			if (val != null)
			{
				nearestPos = NearestPosRef;
			}
			SetNearestRoadway(nearestPos, val);
		}
	}

	private void CheckAddOrRemoveUnlimitedNitroTag()
	{
		if (DisableUnlimitedNitro)
		{
			TryRemoveMotorBuff();
			return;
		}
		if (IsOnNearestRoadway)
		{
			ERoadwaySprintProperty roadwayAutopilotSprintConfig = TransportDefine.getRoadwayAutopilotSprintConfig(NearestRoadway.Roadway);
			if (roadwayAutopilotSprintConfig == ERoadwaySprintProperty.UnlimitedNitro || roadwayAutopilotSprintConfig == ERoadwaySprintProperty.AutoSprint)
			{
				TryAddMotorBuff();
				return;
			}
		}
		TryRemoveMotorBuff();
	}

	private void TryAddMotorBuff()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(MotorRoadUnlimitedNitroTag))
		{
			TagComp?.AddTag(MotorRoadUnlimitedNitroTag);
		}
	}

	private void TryRemoveMotorBuff()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(MotorRoadUnlimitedNitroTag))
		{
			TagComp?.RemoveTag(MotorRoadUnlimitedNitroTag);
		}
	}

	private void OnBanRoadUnlimitedNitroTagChange(int tagId, bool tagExists)
	{
		DisableUnlimitedNitro = tagExists;
	}

	public NearestRoadway GetNearestRoadway()
	{
		return NearestRoadway;
	}

	public void SetNearestRoadway(Nullable nearestPos, UKuroRoadway? nearestRoadway)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (nearestRoadway == null || !nearestPos.HasValue)
		{
			IsOnNearestRoadway = false;
			return;
		}
		if (ActorComp == null)
		{
			IsOnNearestRoadway = false;
			return;
		}
		if (NearestRoadway.NearestPos == null)
		{
			NearestRoadway.NearestPos = Vector.Create();
		}
		Vector nearestPos2 = NearestRoadway.NearestPos;
		FVectorDouble value = nearestPos.Value;
		nearestPos2.FromUeVector(ref value);
		NearestRoadway.Roadway = nearestRoadway;
		double num = Vector.DistSquared(NearestRoadway.NearestPos, ActorComp.ActorLocationProxy);
		double num2 = Math.Pow((double)((float)nearestRoadway.Width / 2f) + AutoPilotModel.Instance.AutoPilotRoadWayWidthOffset, 2.0);
		if (num > num2)
		{
			IsOnNearestRoadway = false;
		}
		else
		{
			IsOnNearestRoadway = true;
		}
	}

	public bool GetIsOnNearestRoadway()
	{
		return IsOnNearestRoadway;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleRoadwayComponent motorcycleRoadwayComponent = (MotorcycleRoadwayComponent)(object)componentTemplate;
		DisableHandle = motorcycleRoadwayComponent.DisableHandle;
		DisableUnlimitedNitro = motorcycleRoadwayComponent.DisableUnlimitedNitro;
		if (motorcycleRoadwayComponent.TransportSystemInner == null)
		{
			TransportSystemInner = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TransportSystemInner), "TransportSystemInner"))
		{
			return false;
		}
		if (motorcycleRoadwayComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (motorcycleRoadwayComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		IsOnNearestRoadway = motorcycleRoadwayComponent.IsOnNearestRoadway;
		if (motorcycleRoadwayComponent.LastPosition != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastPosition), "LastPosition"))
		{
			return false;
		}
		NearestPosRef = motorcycleRoadwayComponent.NearestPosRef;
		if (motorcycleRoadwayComponent.NearestRoadway != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NearestRoadway), "NearestRoadway"))
		{
			return false;
		}
		return true;
	}

	public MotorcycleRoadwayComponent()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
	}
}
