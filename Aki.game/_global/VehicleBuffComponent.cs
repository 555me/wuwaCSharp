public class VehicleBuffComponent : CharacterBuffComponent
{
	public BaseVehiclePerformComponent? VehiclePerformComp;

	public long MotorContextId;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnStart()
	{
		VehiclePerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		MotorContextId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.MotorContextId ?? 0;
		return base.OnStart();
	}

	public override bool HasBuffAuthority()
	{
		int? num = CreatureDataComponent?.GetPlayerId();
		return PlayerInfoModel.Instance.GetId() == num;
	}

	protected override bool NeedBroadcastBuff(ActiveBuffInternal? buff, bool fromServer = false)
	{
		if (buff != null && NoBroadCastBuff.Values.Contains(buff.Id))
		{
			return false;
		}
		return base.NeedBroadcastBuff(buff, fromServer);
	}

	public override void AddBuff(long buffId, AddBuffParam buffParams)
	{
		if (!buffParams.PreMessageId.HasValue && MotorContextId != 0L)
		{
			buffParams.PreMessageId = MotorContextId;
		}
		base.AddBuff(buffId, buffParams);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleBuffComponent vehicleBuffComponent = (VehicleBuffComponent)(object)componentTemplate;
		if (vehicleBuffComponent.VehiclePerformComp == null)
		{
			VehiclePerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehiclePerformComp), "VehiclePerformComp"))
		{
			return false;
		}
		MotorContextId = vehicleBuffComponent.MotorContextId;
		return true;
	}
}
