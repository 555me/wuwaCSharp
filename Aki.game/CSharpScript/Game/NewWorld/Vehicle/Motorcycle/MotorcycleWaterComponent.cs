using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleWaterComponent : EntityComponent
{
	private readonly FVectorDouble WaterAreaDetectExtent = new FVectorDouble(500.0, 500.0, 5000.0);

	private readonly double IMMERSION_DEPTH = -5.0;

	private readonly double LEAVE_MOTOR_DEPTH = 85.0;

	private readonly double SEND_LEAVE_PERIOD = 1000.0;

	private readonly string WATER_COMP_DISABLE_REASON = "OnVehicleBeenEntered";

	public MotorcycleTraceWaterCapability? TraceWaterCapability;

	protected VehicleActorComponent? ActorComp;

	protected VehicleMoveComponent? MoveComp;

	protected BaseTagComponent? TagComp;

	private bool InSwimAreaInternal;

	private double SwimAreaHeightAboveActor;

	private double NextSendLeaveTime;

	private readonly Vector LastPosition = Vector.Create();

	private int? DisableHandle;

	private bool ImmersionInternal;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(VehicleActorComponent),
		typeof(VehicleMoveComponent)
	};

	protected bool Immersion
	{
		get
		{
			return ImmersionInternal;
		}
		set
		{
			if (ImmersionInternal != value)
			{
				ImmersionInternal = value;
				if (value)
				{
					TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.车体浸水"]);
				}
				else
				{
					TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.车体浸水"]);
				}
			}
		}
	}

	public bool InSwimArea
	{
		get
		{
			return InSwimAreaInternal;
		}
		protected set
		{
			if (InSwimAreaInternal != value)
			{
				InSwimAreaInternal = value;
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.MotorcycleWaterAreaChange, value);
				if (SundryModel.Instance.GetModuleDebugLevel("MotorWater") > 0)
				{
					Log.Instance.Info((ELogModule)311, (ELogAuthor)73, "MotorcycleWaterComponent.MotorcycleWaterAreaChange", new ReadOnlySpan<(string, object)>(("InArea", (object)value)));
				}
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private void RefreshSwimAreaHeight()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp != null && !MoveComp.IsStandardGravity)
		{
			InSwimArea = true;
			SwimAreaHeightAboveActor = 500.0;
			return;
		}
		float num = 0f;
		AActor? owner = ActorComp.Owner;
		FVectorDouble actorLocation = ActorComp.ActorLocation;
		InSwimArea = UNavigationSystemV1.D_NavigationGetWaterSurface((UObject)(object)owner, ref actorLocation, ref WaterAreaDetectExtent, ref num, ActorComp.Owner, TSubclassOf<UNavigationQueryFilter>.op_Implicit((UClass)null), 150f);
		if (InSwimArea)
		{
			double num2 = num;
			SwimAreaHeightAboveActor = num2 - ActorComp.ActorLocationProxy.Z + 100.0;
		}
		else
		{
			SwimAreaHeightAboveActor = 0.0;
		}
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		TraceWaterCapability = new MotorcycleTraceWaterCapability(ActorComp);
		TraceWaterCapability.Activate();
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		return true;
	}

	protected override bool OnEnd()
	{
		ActorComp = null;
		MoveComp = null;
		TagComp = null;
		TraceWaterCapability?.Deactivate();
		TraceWaterCapability = null;
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenEntered, OnVehicleBeenEntered);
		EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, OnVehicleBeenLeaved);
		return true;
	}

	protected override void OnTick(float delta)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent actorComp = ActorComp;
		if (LastPosition.Equals(actorComp.ActorLocationProxy, 1.0))
		{
			return;
		}
		LastPosition.DeepCopy(actorComp.ActorLocationProxy);
		RefreshSwimAreaHeight();
		if (!InSwimArea || TraceWaterCapability == null)
		{
			Immersion = false;
			return;
		}
		VehicleMoveComponent? moveComp = MoveComp;
		Nullable val;
		if (moveComp == null)
		{
			val = null;
		}
		else
		{
			UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
			if (vehicleMovement == null)
			{
				val = null;
			}
			else
			{
				UPrimitiveComponent updatedPrimitive = ((UMovementComponent)vehicleMovement).UpdatedPrimitive;
				val = ((updatedPrimitive != null) ? new Nullable(updatedPrimitive.GetCollisionResponseToChannel(KuroCollisionChannel.KuroWater)) : ((Nullable)null));
			}
		}
		Nullable val2 = val;
		TEnumAsByte<ECollisionResponse> val3 = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2);
		if (val2.HasValue && val2.GetValueOrDefault() == val3)
		{
			Immersion = false;
			return;
		}
		TraceWaterResult traceWaterResult = TraceWaterCapability.TraceWater(SwimAreaHeightAboveActor, IMMERSION_DEPTH);
		if (!traceWaterResult.FoundWater)
		{
			Immersion = false;
		}
		else if (TraceWaterCapability.CeilingCheck(traceWaterResult.MinWaterHeight))
		{
			Immersion = false;
		}
		else if ((double)traceWaterResult.MinWaterHeight > LEAVE_MOTOR_DEPTH)
		{
			if (NextSendLeaveTime <= Time.Instance.Now)
			{
				NextSendLeaveTime = Time.Instance.Now + SEND_LEAVE_PERIOD;
				((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>()?.TryLeaveAllAtOnce(ELeaveVehicleType.StandUp, "MotorWater");
				CreatureController.Instance.SetEntityEnable(((EntityComponent)this).Entity, enable: false, "MotorWater", sync: true);
				Immersion = false;
			}
		}
		else if ((double)traceWaterResult.MinWaterHeight > IMMERSION_DEPTH)
		{
			Immersion = true;
		}
		else
		{
			Immersion = false;
		}
	}

	private void OnVehicleBeenEntered(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (DisableHandle.HasValue)
		{
			((EntityComponent)this).Enable((int?)DisableHandle.Value, WATER_COMP_DISABLE_REASON);
		}
		DisableHandle = null;
		RefreshSwimAreaHeight();
	}

	private void OnVehicleBeenLeaved(VehiclePassengerInfo info, bool byChangeRole)
	{
		InSwimArea = false;
		Immersion = false;
		DisableHandle = ((EntityComponent)this).Disable(WATER_COMP_DISABLE_REASON);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleWaterComponent motorcycleWaterComponent = (MotorcycleWaterComponent)(object)componentTemplate;
		if (motorcycleWaterComponent.TraceWaterCapability == null)
		{
			TraceWaterCapability = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TraceWaterCapability), "TraceWaterCapability"))
		{
			return false;
		}
		if (motorcycleWaterComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (motorcycleWaterComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (motorcycleWaterComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		InSwimAreaInternal = motorcycleWaterComponent.InSwimAreaInternal;
		SwimAreaHeightAboveActor = motorcycleWaterComponent.SwimAreaHeightAboveActor;
		NextSendLeaveTime = motorcycleWaterComponent.NextSendLeaveTime;
		if (motorcycleWaterComponent.LastPosition != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastPosition), "LastPosition"))
		{
			return false;
		}
		DisableHandle = motorcycleWaterComponent.DisableHandle;
		ImmersionInternal = motorcycleWaterComponent.ImmersionInternal;
		return true;
	}

	public MotorcycleWaterComponent()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
	}
}
