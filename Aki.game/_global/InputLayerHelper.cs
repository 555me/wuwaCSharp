using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

public class InputLayerHelper
{
	private InputLayer? InputLayer;

	private int LayerEntityId;

	private bool IsEnable;

	public void Init(EInputLayer layerType)
	{
		InputLayer = InputController.Instance.CreateInputLayer(layerType);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		if (IsEnable)
		{
			RemoveInputLayer();
		}
		if (InputLayer != null)
		{
			InputLayer.Clear();
			InputLayer = null;
		}
	}

	public void AddInputLayer()
	{
		if (!IsEnable)
		{
			IsEnable = true;
			RefreshInputLayer();
		}
	}

	public void RemoveInputLayer()
	{
		if (IsEnable)
		{
			IsEnable = false;
			RefreshInputLayer();
		}
	}

	public InputLayer? GetInputLayer()
	{
		return InputLayer;
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		RefreshInputLayer();
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		RefreshInputLayer();
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		RefreshInputLayer();
	}

	private void RefreshInputLayer()
	{
		if (InputLayer == null)
		{
			return;
		}
		if (IsEnable)
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			int? num = getCurrentEntity?.Id;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>() : null);
			}
			CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
			if (characterDriveVehicleComponent != null)
			{
				Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
				if (vehicleEntity != null && ((ObjectBase)vehicleEntity).Valid)
				{
					num = ((ObjectBase)(characterDriveVehicleComponent.VehicleEntity?)).Id;
				}
			}
			int valueOrDefault = num.GetValueOrDefault();
			if (!num.HasValue)
			{
				valueOrDefault = 0;
				num = valueOrDefault;
			}
			if (num != LayerEntityId)
			{
				LayerEntityId = num.Value;
				InputController.Instance.RemoveInputLayer(InputLayer);
				if (num != 0)
				{
					InputController.Instance.AddInputLayer(num.Value, InputLayer);
				}
			}
		}
		else if (LayerEntityId != 0)
		{
			LayerEntityId = 0;
			InputController.Instance.RemoveInputLayer(InputLayer);
		}
	}
}
