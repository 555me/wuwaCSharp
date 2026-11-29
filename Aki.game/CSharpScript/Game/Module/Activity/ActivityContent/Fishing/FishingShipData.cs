using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingShipData
{
	private int CurrentSkinId = 1;

	private bool IsInPortInternal;

	private bool IsSailingInternal;

	private bool IsDrivingInternal;

	private long CreatureDataId;

	private EntityHandle? EntityHandle;

	private BaseAttributeComponent? AttributeComp;

	private int LastPortId;

	public void RefreshData(FishingShipInfo info)
	{
		CurrentSkinId = info.SkinId;
		IsSailingInternal = info.IsSailing;
		IsInPortInternal = info.IsInPort;
		CreatureDataId = info.EntityId;
		LastPortId = info.LastPortId;
		RefreshShipEntity(CreatureDataId);
	}

	public void SetLastPortId(int portId)
	{
		LastPortId = portId;
	}

	public void SetIsInPortInternal(bool isInPortInternal)
	{
		IsInPortInternal = isInPortInternal;
	}

	public void RefreshShipEntity(long creatureDataId)
	{
		if (creatureDataId != CreatureDataId)
		{
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(CreatureDataId);
		WorldEntity worldEntity = entity?.Entity;
		if (entity == null || !entity.Valid)
		{
			return;
		}
		int id = entity.Id;
		if (worldEntity != null && ((Entity)worldEntity).IsStart && id != EntityHandle?.Id)
		{
			ClearShipEntity((ERemoveEntityType)0);
			EntityHandle = entity;
			AttributeComp = ((Entity)worldEntity).GetComponent<BaseAttributeComponent>();
			AActor val = ((Entity)worldEntity).GetComponent<BaseActorComponent>()?.Owner;
			if (val != null && ((UnrealObject)val).IsValid())
			{
				GlobalData.BpEventManager.当捕鱼船创建时.Broadcast(val);
			}
			EventSystem.Instance.Emit(EEventName.FishingShipDataRefresh);
			BaseVehiclePerformComponent component = ((Entity)worldEntity).GetComponent<BaseVehiclePerformComponent>();
			WorldEntity worldEntity2 = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
			bool isDriving = false;
			if (component != null && worldEntity2 != null)
			{
				isDriving = component.IsDriver((Entity)(object)worldEntity2);
			}
			RefreshDriveFishingShipState(isDriving);
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(entity, EEventName.RemoveEntity, ClearShipEntity);
			EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(worldEntity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
			EventSystem.Instance.AddWithTarget<VehiclePassengerInfo, bool>(worldEntity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
			CreateShipMark(EntityHandle);
		}
	}

	private void CreateShipMark(EntityHandle entityHandle)
	{
		if (!GameModeModel.Instance.IsMulti || PlayerInfoModel.Instance.GetId() == OnlineModel.Instance.OwnerId)
		{
			FishingShipMarkCreateInfo info = new FishingShipMarkCreateInfo(new DynamicMarkCreateParams
			{
				TrackTarget = entityHandle.Id,
				MarkConfigId = 8,
				MarkType = EMarkType.FishingShip,
				TrackSource = ETrackSource.MapMark,
				EntityConfigId = entityHandle.PbDataId,
				MapAndDungeonInfo = new MapAndDungeonInfo
				{
					MapConfigId = 8
				}
			});
			MapModel.Instance.RemoveMapMarkByType(EMarkType.FishingShip);
			MapModel.Instance.CreateMapMark(info);
		}
	}

	private void ClearShipEntity(ERemoveEntityType _1 = (ERemoveEntityType)0, EntityHandle _2 = null)
	{
		EntityHandle entityHandle = EntityHandle;
		if (entityHandle != null && EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(entityHandle, EEventName.RemoveEntity, ClearShipEntity))
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(entityHandle, EEventName.RemoveEntity, ClearShipEntity);
			MapModel.Instance.SyncLocalShipLocationToCacheInfo();
			MapModel.Instance.RemoveMapMarkByType(EMarkType.FishingShip);
			MapModel.Instance.TryRecreateShipMark();
		}
		if (entityHandle != null && entityHandle.Entity != null)
		{
			if (EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(entityHandle.Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle))
			{
				EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(entityHandle.Entity, EEventName.OnVehicleBeenEntered, OnEnterVehicle);
			}
			if (EventSystem.Instance.HasWithTarget<VehiclePassengerInfo, bool>(entityHandle.Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle))
			{
				EventSystem.Instance.RemoveWithTarget<VehiclePassengerInfo, bool>(entityHandle.Entity, EEventName.OnVehicleBeenLeaved, OnLeaveVehicle);
			}
		}
		RefreshDriveFishingShipState(isDriving: false);
		EntityHandle = null;
		AttributeComp = null;
	}

	private void OnEnterVehicle(VehiclePassengerInfo _, bool byChangeRole)
	{
		RefreshDriveFishingShipState(isDriving: true);
	}

	private void OnLeaveVehicle(VehiclePassengerInfo _, bool byChangeRole)
	{
		RefreshDriveFishingShipState(isDriving: false);
	}

	private void RefreshDriveFishingShipState(bool isDriving)
	{
		IsDrivingInternal = isDriving;
		EventSystem.Instance.Emit(EEventName.DriveFishingShipStateChanged, isDriving);
	}

	public long GetCreatureDataId()
	{
		return CreatureDataId;
	}

	public EntityHandle? GetEntityHandle()
	{
		EntityHandle entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			return entityHandle;
		}
		return null;
	}

	public float GetCurrentHp()
	{
		return AttributeComp?.GetCurrentValue((EAttributeType)3) ?? 0f;
	}

	public float GetMaxHp()
	{
		return AttributeComp?.GetCurrentValue((EAttributeType)2) ?? 0f;
	}

	public int GetCurrentSkinId()
	{
		return CurrentSkinId;
	}

	public void AddAttributeListener(EAttributeType attrId, Action<EAttributeType, float, float> callback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AttributeComp?.AddListener(attrId, callback);
	}

	public void RemoveAttributeListener(EAttributeType attrId, Action<EAttributeType, float, float> callback)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AttributeComp?.RemoveListener(attrId, callback);
	}

	public float GetAttributeValue(EAttributeType attrId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		return AttributeComp?.GetCurrentValue(attrId) ?? 0f;
	}

	public bool IsShipInPort()
	{
		return IsInPortInternal;
	}

	public bool IsShipSailing()
	{
		return IsSailingInternal;
	}

	public bool IsShipDriving()
	{
		return IsDrivingInternal;
	}

	public int GetLastPortId()
	{
		return LastPortId;
	}
}
