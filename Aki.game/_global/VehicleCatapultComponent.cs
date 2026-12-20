using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class VehicleCatapultComponent : EntityComponent
{
	protected VehicleActorComponent? ActorComp;

	protected VehicleMoveComponent? MoveComp;

	protected float RunTime;

	protected BigJumpUnit? CatapultUnit;

	protected int? DisableKey;

	protected int? DisableUeMovementKey;

	private bool TakeOverMoveInternal;

	[StaticVariableRuleIgnore]
	protected static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	protected static readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private bool NotClearDownVelocity;

	private bool PreciseMode;

	private bool HasReachedTarget;

	private const float DEBUG_SPHERE_RADIUS = 50f;

	private const int DEBUG_SPHERE_SEGMENTS = 12;

	private const float DEBUG_SPHERE_DURATION = 5f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor DebugHighestColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor DebugTargetColor = new FLinearColor(0f, 1f, 0f, 1f);

	public bool DebugDraw;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(VehicleActorComponent),
		typeof(VehicleMoveComponent)
	};

	protected bool TakeOverMove
	{
		get
		{
			return TakeOverMoveInternal;
		}
		set
		{
			if (TakeOverMoveInternal == value)
			{
				return;
			}
			TakeOverMoveInternal = value;
			if (!((EntityComponent)this).Active)
			{
				return;
			}
			if (value)
			{
				if (!DisableUeMovementKey.HasValue)
				{
					UeVehicleMovementTickManageComponent component = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
					DisableUeMovementKey = ((component != null) ? new int?(((EntityComponent)component).Disable("Catapult")) : ((int?)null));
				}
				MoveComp.SetMotorSubState((EMotorSubState)3, ESetMotorSubStateSource.Catapult);
			}
			else if (DisableUeMovementKey.HasValue)
			{
				UeVehicleMovementTickManageComponent component2 = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
				if (component2 != null)
				{
					((EntityComponent)component2).Enable(DisableUeMovementKey, "Catapult");
				}
				DisableUeMovementKey = null;
			}
		}
	}

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected void OnLeaveVehicleWrapper(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (!byChangeRole)
		{
			StopCatapult();
		}
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CatapultUnit = new BigJumpUnit();
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		ActorComp = ((EntityComponent)this).Entity.GetComponent<VehicleActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		DisableKey = ((EntityComponent)this).Disable("[VehicleCatapult.OnStart] 默认Disable");
		Entity entity = ((EntityComponent)this).Entity;
		if ((int)((entity == null) ? ((Nullable)null) : entity.GetComponent<BaseVehiclePerformComponent>()?.VehicleType).GetValueOrDefault() != 5)
		{
			return true;
		}
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, (Delegate)new Action<VehiclePassengerInfo, bool>(OnLeaveVehicleWrapper));
		return true;
	}

	protected override bool OnEnd()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		Entity entity = ((EntityComponent)this).Entity;
		if ((int)((entity == null) ? ((Nullable)null) : entity.GetComponent<BaseVehiclePerformComponent>()?.VehicleType).GetValueOrDefault() != 5)
		{
			return true;
		}
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnVehicleBeenLeaved, (Delegate)new Action<VehiclePassengerInfo, bool>(OnLeaveVehicleWrapper));
		return true;
	}

	protected override void OnEnable()
	{
		((EntityComponent)this).OnEnable();
		VehicleMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
			if (vehicleMovement != null)
			{
				vehicleMovement.EnableFixFlyMode(true, (EFixFlyModeType)1);
			}
		}
		if (TakeOverMove)
		{
			if (!DisableUeMovementKey.HasValue)
			{
				UeVehicleMovementTickManageComponent component = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
				DisableUeMovementKey = ((component != null) ? new int?(((EntityComponent)component).Disable("Catapult")) : ((int?)null));
			}
			MoveComp.SetMotorSubState((EMotorSubState)3, ESetMotorSubStateSource.Catapult);
		}
	}

	protected override void OnDisable(string reason)
	{
		((EntityComponent)this).OnDisable(reason);
		VehicleMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UKuroVehicleMovementComponent? vehicleMovement = moveComp.VehicleMovement;
			if (vehicleMovement != null)
			{
				vehicleMovement.EnableFixFlyMode(false, (EFixFlyModeType)1);
			}
		}
		if (DisableUeMovementKey.HasValue)
		{
			UeVehicleMovementTickManageComponent component = ((EntityComponent)this).Entity.GetComponent<UeVehicleMovementTickManageComponent>();
			if (component != null)
			{
				((EntityComponent)component).Enable(DisableUeMovementKey, "Catapult");
			}
			DisableUeMovementKey = null;
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if ((double)delta < 1E-08)
		{
			return;
		}
		float num = Math.Min(50f, delta) * 0.001f;
		if (PreciseMode)
		{
			float time = Math.Min(CatapultUnit.TimeLength, RunTime + num);
			CatapultUnit.GetLocation(time, TmpVector);
			if (TakeOverMove)
			{
				CatapultUnit.GetQuat(time, TmpQuat);
				VehicleActorComponent? actorComp = ActorComp;
				FVectorDouble location = TmpVector.ToUeVector(false);
				FQuat val = TmpQuat.ToUeQuat();
				actorComp.SetActorLocationAndRotation(location, val.Rotator(), "VehicleCatapult", sweep: true);
			}
			else
			{
				ActorComp.SetActorLocation(TmpVector.ToUeVector(false), "VehicleCatapult");
			}
		}
		else
		{
			CatapultUnit.GetOffset(RunTime, num, TmpVector);
			if (TakeOverMove)
			{
				CatapultUnit.GetQuatOffset(RunTime, num, TmpQuat);
				ActorComp.AddActorWorldOffsetAndQuat(TmpVector.ToUeVector(false), TmpQuat.ToUeQuat(), "VehicleCatapult");
			}
			else
			{
				ActorComp.AddActorWorldOffset(TmpVector.ToUeVector(false), "VehicleCatapult");
			}
		}
		RunTime += num;
		if (TakeOverMove)
		{
			CatapultUnit.GetSpeed(RunTime, TmpVector);
			MoveComp.SetForceSpeed((IVector)(object)TmpVector);
		}
		else if (!NotClearDownVelocity)
		{
			TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
			if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector) < 0.0)
			{
				GravityUtils.Instance.SetZnInGravityForActor(ActorComp, TmpVector, 0.0);
				MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			}
		}
		if (RunTime >= CatapultUnit.TimeLength)
		{
			if (PreciseMode)
			{
				CatapultUnit.GetLocation(CatapultUnit.TimeLength, TmpVector);
				TmpVector.SubtractionEqual(ActorComp.ActorLocationProxy);
				HasReachedTarget = TmpVector.SizeSquared() <= 100.0;
				TmpVector.DeepCopy(ActorComp.ActorVelocityProxy);
				GravityUtils.Instance.SetZnInGravityForActor(ActorComp, TmpVector, 0.0);
				ActorComp.ActorVelocityProxy.Subtraction(TmpVector, TmpVector);
				MoveComp.SetForceSpeed((IVector)(object)TmpVector);
			}
			else
			{
				HasReachedTarget = true;
			}
			DisableKey = ((EntityComponent)this).Disable("[VehicleCatapult.OnTick] Catapult结束");
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
			buffer[1] = ("CatapultUnit", CatapultUnit);
			instance.Info((ELogModule)85, (ELogAuthor)6, "StopCatapult ByNew", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetConfig(float time1, Vector startPoint, Vector middlePoint, Vector endPoint, string curvePath = "", float gravity2 = 1960f, Rotator? endRotator = null, Vector? gravityDirect = null, string rotatorCurve = "")
	{
		CatapultUnit.SetAll(time1, startPoint, middlePoint, endPoint, curvePath, gravity2, endRotator, gravityDirect, rotatorCurve, ActorComp?.ActorQuatProxy);
	}

	public void StartCatapult(bool takeOverMove = false, bool notClearDownVelocity = false, bool preciseMode = false)
	{
		if (!DisableKey.HasValue)
		{
			DisableKey = ((EntityComponent)this).Disable("[VehicleCatapult.StartCatapult] 中途打断重入");
		}
		NotClearDownVelocity = notClearDownVelocity;
		PreciseMode = preciseMode;
		HasReachedTarget = false;
		CatapultUnit.SetStartPoint(ActorComp.ActorLocationProxy);
		CatapultUnit.Init();
		RunTime = 0f;
		if (DebugDraw)
		{
			DrawDebugPoints();
			DebugDraw = false;
		}
		TakeOverMove = takeOverMove;
		if (DisableKey.HasValue)
		{
			((EntityComponent)this).Enable(DisableKey, "VehicleCatapult.StartCatapult");
			DisableKey = null;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Actor", ((UnrealUObject)ActorComp.Actor).GetName());
		buffer[1] = ("CatapultUnit", CatapultUnit);
		instance.Info((ELogModule)85, (ELogAuthor)6, "StartCatapult", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void DrawDebugPoints()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector;
		CatapultUnit.GetLocation(CatapultUnit.RisingTime, tmpVector);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)ActorComp.Actor, tmpVector.ToUeVector(false), 50f, 12, (Nullable)DebugHighestColor, 5f, 0f);
		CatapultUnit.GetLocation(CatapultUnit.TimeLength, tmpVector);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)ActorComp.Actor, tmpVector.ToUeVector(false), 50f, 12, (Nullable)DebugTargetColor, 5f, 0f);
	}

	public BigJumpUnit? GetCatapultUnit()
	{
		return CatapultUnit;
	}

	public bool GetHasReachedTarget()
	{
		return HasReachedTarget;
	}

	public void StopCatapult()
	{
		Log.Instance.Info((ELogModule)246, (ELogAuthor)6, "StopCatapult", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		if (CatapultUnit != null)
		{
			RunTime = CatapultUnit.TimeLength + 1f;
		}
		if (!DisableKey.HasValue)
		{
			DisableKey = ((EntityComponent)this).Disable("[VehicleCatapult.OnTick] Catapult打断");
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleCatapultComponent vehicleCatapultComponent = (VehicleCatapultComponent)(object)componentTemplate;
		if (vehicleCatapultComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (vehicleCatapultComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		RunTime = vehicleCatapultComponent.RunTime;
		if (vehicleCatapultComponent.CatapultUnit == null)
		{
			CatapultUnit = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CatapultUnit), "CatapultUnit"))
		{
			return false;
		}
		DisableKey = vehicleCatapultComponent.DisableKey;
		DisableUeMovementKey = vehicleCatapultComponent.DisableUeMovementKey;
		TakeOverMoveInternal = vehicleCatapultComponent.TakeOverMoveInternal;
		NotClearDownVelocity = vehicleCatapultComponent.NotClearDownVelocity;
		PreciseMode = vehicleCatapultComponent.PreciseMode;
		HasReachedTarget = vehicleCatapultComponent.HasReachedTarget;
		DebugDraw = vehicleCatapultComponent.DebugDraw;
		return true;
	}

	static VehicleCatapultComponent()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
	}
}
