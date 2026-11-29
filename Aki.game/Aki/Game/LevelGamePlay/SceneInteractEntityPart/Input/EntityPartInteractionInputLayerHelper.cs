using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart.Input;

public sealed class EntityPartInteractionInputLayerHelper
{
	private EntityPartInteractionInputLayer? InputLayer;

	private int LayerEntityId;

	private bool IsEnabled;

	public bool Init(Func<bool> tryInteract)
	{
		InputLayer = InputController.Instance.CreateInputLayer(EInputLayer.EntityPartInteraction) as EntityPartInteractionInputLayer;
		if (InputLayer == null)
		{
			return false;
		}
		InputLayer.Init(tryInteract);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		return true;
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		SetEnabled(enabled: false);
		InputLayer?.Clear();
		InputLayer = null;
	}

	public EntityPartInteractionInputLayer? GetInputLayer()
	{
		return InputLayer;
	}

	public void SetEnabled(bool enabled)
	{
		if (IsEnabled != enabled)
		{
			IsEnabled = enabled;
			RefreshInputLayer();
		}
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
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity?.Entity != null && info.PassengerEntity != null && ((ObjectBase)getCurrentEntity.Entity).Id == ((ObjectBase)info.PassengerEntity).Id)
		{
			RefreshInputLayer(IsEnabled ? getCurrentEntity.Id : 0);
		}
		else
		{
			RefreshInputLayer();
		}
	}

	private void RefreshInputLayer()
	{
		if (InputLayer != null)
		{
			RefreshInputLayer(IsEnabled ? ResolveInputEntityId() : 0);
		}
	}

	private void RefreshInputLayer(int layerEntityId)
	{
		if (InputLayer != null && layerEntityId != LayerEntityId)
		{
			LayerEntityId = layerEntityId;
			InputController.Instance.RemoveInputLayer(InputLayer);
			if (LayerEntityId != 0)
			{
				InputController.Instance.AddInputLayer(LayerEntityId, InputLayer);
			}
		}
	}

	private static int ResolveInputEntityId()
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		int result = getCurrentEntity?.Id ?? 0;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterDriveVehicleComponent>()?.VehicleEntity);
		}
		Entity val = (Entity)obj;
		if (val != null && ((ObjectBase)val).Valid && val.GetComponent<VehicleInputComponent>() != null)
		{
			result = ((ObjectBase)val).Id;
		}
		return result;
	}
}
