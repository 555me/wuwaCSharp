using System;
using CSharpScript.Game.Common.Event;

public class BindBuffToVehicleEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	public long[] BuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			BuffIds = Array.Empty<long>();
			return;
		}
		string[] array = extraEffectParameters_[0].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnCreated()
	{
		if (CheckAuthority())
		{
			EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(ExactOwnerEntity, EEventName.OnEnterVehicle, OnEnterVehicle);
			EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(ExactOwnerEntity, EEventName.OnLeaveVehicle, OnLeaveVehicle);
			Entity? exactOwnerEntity = ExactOwnerEntity;
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<CharacterDriveVehicleComponent>() : null);
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsDriver)
			{
				AddBuffVehicle(characterDriveVehicleComponent.VehicleEntity, "OnCreated");
			}
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		if (CheckAuthority())
		{
			EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(ExactOwnerEntity, EEventName.OnEnterVehicle, OnEnterVehicle);
			EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(ExactOwnerEntity, EEventName.OnLeaveVehicle, OnLeaveVehicle);
			Entity? exactOwnerEntity = ExactOwnerEntity;
			CharacterDriveVehicleComponent characterDriveVehicleComponent = ((exactOwnerEntity != null) ? exactOwnerEntity.GetComponent<CharacterDriveVehicleComponent>() : null);
			if (characterDriveVehicleComponent != null && characterDriveVehicleComponent.IsDriver)
			{
				RemoveBuffVehicle(characterDriveVehicleComponent.VehicleEntity, "OnRemoved");
			}
		}
	}

	protected void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver)
		{
			AddBuffVehicle(info.VehicleEntity, "OnEnterVehicle");
		}
	}

	protected void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsDriver)
		{
			RemoveBuffVehicle(info.VehicleEntity, "OnLeaveVehicle");
		}
	}

	private void AddBuffVehicle(Entity? vehicleEntity, string reason, int? stackCount = null)
	{
		IActiveBuff pendingBuff = PendingBuff;
		if (vehicleEntity == null || pendingBuff == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("vehicleEntityValid", vehicleEntity != null);
			buffer[2] = ("buffValid", pendingBuff != null);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "AddBuffToVehicleInvalid", buffer);
			return;
		}
		VehicleBuffComponent component = vehicleEntity.GetComponent<VehicleBuffComponent>();
		if (component != null)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				component.AddIterativeBuff(buffId, pendingBuff, stackCount ?? pendingBuff.StackCount, isIterable: false, "BindBuffToVehicle:" + reason);
			}
		}
	}

	private void RemoveBuffVehicle(Entity? vehicleEntity, string reason, int? stackCount = null)
	{
		IActiveBuff pendingBuff = PendingBuff;
		if (vehicleEntity == null || pendingBuff == null)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? ownerEntity = OwnerEntity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("buffId", BuffId);
			buffer[1] = ("vehicleEntityValid", vehicleEntity != null);
			buffer[2] = ("buffValid", pendingBuff != null);
			instance.Warn(CombatLog.EDebugModule.Buff, ownerEntity, "RemoveBindBuffVehicleInvalid", buffer);
			return;
		}
		VehicleBuffComponent component = vehicleEntity.GetComponent<VehicleBuffComponent>();
		if (component != null)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				component.RemoveBuff(buffId, stackCount ?? (-1), "BindBuffToVehicle:" + reason, pendingBuff.MessageId);
			}
		}
	}

	public override void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
		UpdateVehicleBuffStack(newCount, oldCount);
	}

	public override void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
		UpdateVehicleBuffStack(newCount, oldCount);
	}

	private void UpdateVehicleBuffStack(int newCount, int oldCount)
	{
		if (!CheckAuthority() || newCount == oldCount)
		{
			return;
		}
		Entity? ownerEntity = OwnerEntity;
		CharacterDriveVehicleComponent characterDriveVehicleComponent = ((ownerEntity != null) ? ownerEntity.GetComponent<CharacterDriveVehicleComponent>() : null);
		if (characterDriveVehicleComponent == null || !characterDriveVehicleComponent.IsDriver)
		{
			return;
		}
		Entity vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
		if (vehicleEntity != null)
		{
			if (newCount > oldCount)
			{
				AddBuffVehicle(vehicleEntity, "OnStackIncreased", newCount - oldCount);
			}
			else
			{
				RemoveBuffVehicle(vehicleEntity, "OnStackDecreased", oldCount - newCount);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return "绑定buff到骑乘的载具上" + string.Join(",", BuffIds);
	}
}
