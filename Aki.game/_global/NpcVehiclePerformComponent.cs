using AkiClient.Game.Aki.Data.Level.Vehicle;

public class NpcVehiclePerformComponent : BaseVehiclePerformComponent
{
	public float ObstacleHalfLength = 150f;

	public float ObstacleHalfWidth = 80f;

	public float WaypointHalfLength = 220f;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		CanBeenManipulated = false;
		if (!InitVehicleConfig())
		{
			return false;
		}
		return true;
	}

	protected override void OnPostActivate()
	{
		base.OnPostActivate();
		NpcVehicleRiderController.Instance.TryRegisterNpcVehicle(((EntityComponent)this).Entity);
	}

	protected override bool OnEnd()
	{
		if (!base.OnEnd())
		{
			return false;
		}
		NpcVehicleRiderController.Instance.TryUnregisterNpcVehicle(((EntityComponent)this).Entity);
		return true;
	}

	protected override bool InitVehicleConfig()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		BP_VehicleConfig_C bP_VehicleConfig_C = LoadVehicleConfigAsset();
		Config = new VehicleConfig(((EntityComponent)this).Entity, bP_VehicleConfig_C);
		ConfigInternal = Config.DeepCopy();
		if ((int)VehicleType == 9)
		{
			ObstacleHalfLength = (bP_VehicleConfig_C as BP_WoodenOxenAndFlowingHorsesConfig_C).ObstacleHalfLength;
			ObstacleHalfWidth = (bP_VehicleConfig_C as BP_WoodenOxenAndFlowingHorsesConfig_C).ObstacleHalfWidth;
			WaypointHalfLength = (bP_VehicleConfig_C as BP_WoodenOxenAndFlowingHorsesConfig_C).WaypointHalfLength;
		}
		return Config.Init();
	}

	public override bool TryEnter(Entity entity, int seat)
	{
		return base.TryEnterAtOnce(entity, seat) > 0;
	}

	public override bool TryLeave(Entity entity, ELeaveVehicleType type = ELeaveVehicleType.Launch)
	{
		return base.TryLeaveAtOnce(entity, type) > 0;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcVehiclePerformComponent npcVehiclePerformComponent = (NpcVehiclePerformComponent)(object)componentTemplate;
		ObstacleHalfLength = npcVehiclePerformComponent.ObstacleHalfLength;
		ObstacleHalfWidth = npcVehiclePerformComponent.ObstacleHalfWidth;
		WaypointHalfLength = npcVehiclePerformComponent.WaypointHalfLength;
		return true;
	}
}
