using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.TreasureHunt;

[Controller(0)]
public class TreasureHuntController : ControllerBase
{
	private int CompassShowState;

	private int NearbyTrackingEntityId;

	private static TreasureHuntController? _Instance;

	public static TreasureHuntController Instance => _Instance;

	protected override bool OnInit()
	{
		Reset();
		EventSystem.Instance.Add<Entity>(EEventName.OnEnterNearbyTrackRange, OnAddCompassTrack);
		EventSystem.Instance.Add<Entity>(EEventName.OnLeaveNearbyTrackRange, OnRemoveCompassTrack);
		EventSystem.Instance.Add<Entity>(EEventName.RemoveNearbyTrack, OnRemoveCompassTrack);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		return true;
	}

	protected override bool OnClear()
	{
		Reset();
		EventSystem.Instance.Remove<Entity>(EEventName.OnEnterNearbyTrackRange, OnAddCompassTrack);
		EventSystem.Instance.Remove<Entity>(EEventName.OnLeaveNearbyTrackRange, OnRemoveCompassTrack);
		EventSystem.Instance.Remove<Entity>(EEventName.RemoveNearbyTrack, OnRemoveCompassTrack);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		Reset();
		return true;
	}

	private void Reset()
	{
		CompassShowState = 0;
		NearbyTrackingEntityId = 0;
		SetCompassActive(isVisible: false, EShowTrackReason.TrackCount, isShowLog: false);
	}

	private void OnAddCompassTrack(Entity? entity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			SceneItemNearbyTrackingComponent component = entity.GetComponent<SceneItemNearbyTrackingComponent>();
			if (component != null && ((EntityComponent)component).Valid && (int)component.TrackConfigType == 2)
			{
				AddCompassTrack(((ObjectBase)entity).Id);
			}
		}
	}

	private void OnRemoveCompassTrack(Entity? entity)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			SceneItemNearbyTrackingComponent component = entity.GetComponent<SceneItemNearbyTrackingComponent>();
			if (component != null && ((EntityComponent)component).Valid && (int)component.TrackConfigType == 2)
			{
				RemoveCompassTrack(((ObjectBase)entity).Id);
			}
		}
	}

	private void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (info.IsRolePassenger(control: true))
		{
			TreasureHuntModel.Instance.SetDetectVehicleType(info.VehicleType);
		}
	}

	private void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsRolePassenger(control: true))
		{
			TreasureHuntModel.Instance.SetDetectVehicleType(null);
		}
	}

	public void AddCompassTrack(int entityId)
	{
		if (!TreasureHuntModel.Instance.IsInTracking(entityId))
		{
			TreasureHuntModel.Instance.AddCompassTrack(entityId);
		}
	}

	public void RemoveCompassTrack(int entityId)
	{
		if (TreasureHuntModel.Instance.IsInTracking(entityId))
		{
			TreasureHuntModel.Instance.RemoveCompassTrack(entityId);
			if (NearbyTrackingEntityId == entityId)
			{
				ClearNearbyTrack();
			}
		}
	}

	public void SetCompassActive(bool isVisible, EShowTrackReason reason, bool isShowLog = true)
	{
		int compassShowState = CompassShowState;
		int num = (CompassShowState = VisibleStateUtil.SetVisible(CompassShowState, isVisible, (int)reason));
		if (num != compassShowState)
		{
			bool compassActive = num == 0;
			TreasureHuntModel.Instance.SetCompassActive(compassActive);
		}
	}

	public void SetNearbyTrack(int entityId)
	{
		ClearNearbyTrack();
		WorldEntity worldEntity = CreatureModel.Instance.GetEntityById(entityId)?.Entity;
		SceneItemNearbyTrackingComponent sceneItemNearbyTrackingComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemNearbyTrackingComponent>() : null);
		if (worldEntity != null && sceneItemNearbyTrackingComponent != null)
		{
			TrackData data = new TrackData
			{
				TrackSource = ETrackSource.NearbyTrack,
				Id = entityId,
				IconPath = (sceneItemNearbyTrackingComponent.IconPath ?? string.Empty),
				TrackTarget = new TTrackTarget_AActor(CharacterController.Instance.GetActorByEntity((Entity)(object)worldEntity)),
				TrackType = sceneItemNearbyTrackingComponent.TrackType,
				Offset = sceneItemNearbyTrackingComponent.IconOffset,
				IsSubTrack = false
			};
			TrackController.Instance.StartTrack(data);
			NearbyTrackingEntityId = entityId;
			TreasureHuntModel.Instance.SetNearbyTrack(entityId);
		}
	}

	public void ClearNearbyTrack()
	{
		if (NearbyTrackingEntityId != 0)
		{
			TrackController.Instance.EndTrack(ETrackSource.NearbyTrack, NearbyTrackingEntityId);
			NearbyTrackingEntityId = 0;
		}
		TreasureHuntModel.Instance.ClearNearbyTrack();
	}

	public static TreasureHuntController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TreasureHuntController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TreasureHuntController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
