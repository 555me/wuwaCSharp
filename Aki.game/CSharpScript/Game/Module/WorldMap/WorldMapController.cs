using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

namespace CSharpScript.Game.Module.WorldMap;

public class WorldMapController : UiControllerBase
{
	private TimerHandle? CheckStreamingCompletedTimerId;

	private List<int>? OpenFuncList;

	private static WorldMapController? _Instance;

	public static WorldMapController Instance => _Instance;

	protected override bool OnInit()
	{
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.WorldMapView, RegisterOpenView);
		return true;
	}

	private void RegisterOpenView()
	{
		OpenView(EOpenMapType.HotKey, isBattleViewOpen: true);
	}

	protected override bool OnLeaveLevel()
	{
		if (CheckStreamingCompletedTimerId != null && TimerSystem.GameplayTimeInstance.Has(CheckStreamingCompletedTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckStreamingCompletedTimerId);
		}
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenFunctionView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseFunctionView);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CsNotifyTsOpenWorldMapView, (Delegate)new Action<EMarkType, int, bool>(OnCsNotifyOpenWorldMapView));
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OpenView, (Delegate)new Action<EUiViewName, int>(OnOpenFunctionView));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseFunctionView));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CsNotifyTsOpenWorldMapView, (Delegate)new Action<EMarkType, int, bool>(OnCsNotifyOpenWorldMapView));
	}

	private void OnOpenFunctionView(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.FunctionOpenView))
		{
			OpenFuncList = FunctionModel.Instance.GetNewOpenFunctionIdList();
		}
	}

	private void OnCloseFunctionView(EUiViewName viewName, int viewId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		if (viewName != EUiViewName.FunctionOpenView || OpenFuncList == null)
		{
			return;
		}
		Nullable val = null;
		foreach (int openFunc in OpenFuncList)
		{
			val = MapConfig.Instance.GetMapMarkFuncTypeConfigByFuncId(openFunc);
			if (val.HasValue)
			{
				break;
			}
		}
		if (!val.HasValue)
		{
			return;
		}
		WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams
		{
			MarkType = EMarkType.None,
			MarkId = 0
		};
		MapMarkRelativeSubType value = val.Value;
		IntVector value2 = value.Position.Value;
		double num = value2.X;
		value = val.Value;
		value2 = value.Position.Value;
		worldMapViewOpenParams.StartWorldPosition = Vector2D.Create(num, (double)value2.Y);
		value = val.Value;
		worldMapViewOpenParams.StartScale = value.Scale;
		worldMapViewOpenParams.OpenFogId = 0;
		WorldMapViewOpenParams data = worldMapViewOpenParams;
		if (!LoadingModel.Instance.IsLoading)
		{
			OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
			MapLifeEventTriggerParam<MapLifeEventTriggerLevelPlayParam> mapLifeEventTriggerParam = new MapLifeEventTriggerParam<MapLifeEventTriggerLevelPlayParam>
			{
				State = true
			};
			MapLifeEventTriggerLevelPlayParam mapLifeEventTriggerLevelPlayParam = new MapLifeEventTriggerLevelPlayParam
			{
				RelativeType = EMarkRelativeType.LevelPlay
			};
			value = val.Value;
			mapLifeEventTriggerLevelPlayParam.RelativeSubType = value.Id;
			mapLifeEventTriggerParam.Data = mapLifeEventTriggerLevelPlayParam;
			MapLifeEventTriggerParam<MapLifeEventTriggerLevelPlayParam> value3 = mapLifeEventTriggerParam;
			if (MapModel.Instance.MapLifeEventListenerTriggerMap != null)
			{
				MapModel.Instance.MapLifeEventListenerTriggerMap[EMapLifeEventListenerType.SceneGameplayUnlock] = value3;
			}
		}
	}

	public void TryTeleport(int teleportId, TOnTelSuccessCallBack? successAction = null)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (!TeleportModel.Instance.AllowTeleportByUi)
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleTransmitLimit");
		}
		else
		{
			if (TryRecallTeleport(teleportId, successAction))
			{
				return;
			}
			if (MapModel.Instance.IsInstanceTeleportUnlock(teleportId))
			{
				TryEntityTeleport(teleportId, successAction);
				return;
			}
			Nullable teleportConfigById = MapConfig.Instance.GetTeleportConfigById(teleportId);
			if (!teleportConfigById.HasValue)
			{
				MapLogger.Error((ELogAuthor)87, "[地图系统]传送失败,找不到传送配置", ("teleportId", (object)teleportId));
				return;
			}
			WorldMapModel instance = WorldMapModel.Instance;
			Teleporter value = teleportConfigById.Value;
			int teleportEntityConfigId = value.TeleportEntityConfigId;
			value = teleportConfigById.Value;
			Vector entityPosition = instance.GetEntityPosition(teleportEntityConfigId, value.MapId);
			if (QuestNewController.Instance.IsTrackPositionOutFailRange(entityPosition))
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.TeleportOutOfQuestRangeConfirm);
				confirmBoxDataNew.FunctionMap[2] = () =>
				{
					TeleportMisc.SendTeleportTransferRequest(teleportId);
					successAction?.Invoke();
				};
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else
			{
				TeleportMisc.SendTeleportTransferRequest(teleportId);
				successAction?.Invoke();
			}
		}
	}

	public void TryEntityTeleport(int teleportId, TOnTelSuccessCallBack? successAction = null)
	{
		if (!TeleportModel.Instance.AllowTeleportByUi)
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleTransmitLimit");
		}
		else if (!TryRecallTeleport(teleportId, successAction) && MapModel.Instance.IsInstanceTeleportUnlock(teleportId))
		{
			TeleportMisc.SendTeleportTransferRequestByEntityId(teleportId);
			successAction?.Invoke();
		}
	}

	private bool TryRecallTeleport(int markId, TOnTelSuccessCallBack? successAction)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (configMark.HasValue)
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			if (valueOrDefault.MarkFuncType == 1)
			{
				RecallQuestController.Instance.RequestRecallTeleportToMarkId(markId);
				successAction?.Invoke();
				return true;
			}
		}
		return false;
	}

	public void TryTeleportByEntityId(int instEntityTeleportId, TOnTelSuccessCallBack? successAction = null)
	{
		if (!TeleportModel.Instance.AllowTeleportByUi)
		{
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleTransmitLimit");
		}
		else if (!MapConfig.Instance.GetIsInstanceTeleporterExist(instEntityTeleportId))
		{
			MapLogger.Error((ELogAuthor)87, "[地图系统]传送失败,找不到传送配置", ("InstEntityTeleportId", (object)instEntityTeleportId));
		}
		else if (MapConfig.Instance.GetInstEntityTeleportConfigById(instEntityTeleportId).HasValue)
		{
			TeleportMisc.SendTeleportTransferRequestByEntityId(instEntityTeleportId);
			successAction?.Invoke();
		}
	}

	public void MapOpenPush(int openType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		MapOpenPush val = new MapOpenPush
		{
			OpenType = (MapOpenType)openType
		};
		Net.Instance.Send((EPushMessageId)19141, (IMessage)(object)val);
	}

	public void OpenView(EOpenMapType openType, bool isBattleViewOpen, object? data = null, Action<bool, int>? callback = null)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (WorldMapModel.Instance.PendingOpenWorldMapQuestId.HasValue)
		{
			if (EventSystem.Instance.Has(EEventName.AfterLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(OnChildQuestNodeStatusChanged)))
			{
				EventSystem.Instance.Remove(EEventName.AfterLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(OnChildQuestNodeStatusChanged));
			}
			WorldMapModel.Instance.PendingOpenWorldMapQuestId = null;
		}
		WorldMapModel.Instance.IsBattleViewOpen = isBattleViewOpen;
		if (UiManager.Instance.IsViewOpen(EUiViewName.WorldMapView) || UiManager.Instance.IsViewHide(EUiViewName.WorldMapView))
		{
			UniTaskExtensions.ContinueWith<bool>(UiManager.Instance.CloseViewAsync(EUiViewName.WorldMapView), (Action<bool>)((bool _) =>
			{
				OpenWorldMapViewFunc();
			}));
		}
		else
		{
			OpenWorldMapViewFunc();
		}
		void OpenWorldMapViewFunc()
		{
			UiManager.Instance.OpenView(EUiViewName.WorldMapView, data, (bool isSuccess, int viewId) =>
			{
				if (isSuccess)
				{
					MapOpenPush((int)openType);
				}
				WorldMapModel.Instance.IsBattleViewOpen = false;
				callback?.Invoke(isSuccess, viewId);
			});
		}
	}

	public void FocalMarkItem(EMarkType markType, int markId)
	{
		WorldMapModel instance = WorldMapModel.Instance;
		EMarkType? currentFocalMarkType = instance.CurrentFocalMarkType;
		int? currentFocalMarkId = instance.CurrentFocalMarkId;
		if (currentFocalMarkType != markType || currentFocalMarkId != markId)
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.ItemTipsView))
			{
				UiManager.Instance.CloseView(EUiViewName.ItemTipsView);
			}
			if (UiManager.Instance.IsViewShow(EUiViewName.CommonRewardView))
			{
				UiManager.Instance.CloseView(EUiViewName.CommonRewardView);
			}
		}
		instance.CurrentFocalMarkType = markType;
		instance.CurrentFocalMarkId = markId;
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			UiManager.Instance.CloseAllPopView();
			EventSystem.Instance.Emit(EEventName.CloseAllExtraUiFromMap);
			EventSystem.Instance.Emit(EEventName.OnWorldMapTrackMarkItem, markType, markId);
			return;
		}
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkType = markType,
			MarkId = markId,
			OpenFogId = 0
		};
		OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, data, (bool success, int viewId) =>
		{
			if (success)
			{
				UiManager.Instance.CloseAllPopView();
			}
		});
	}

	public void ClearFocalMarkItem()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		instance.CurrentFocalMarkType = null;
		instance.CurrentFocalMarkId = null;
	}

	public void CloseWorldMap()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			EventSystem.Instance.Emit(EEventName.DestroyAllUiCameraAnimationHandles);
			UiManager.Instance.ResetToBattleView();
		}
		else if (UiManager.Instance.IsViewShow(EUiViewName.FunctionView))
		{
			UiManager.Instance.CloseView(EUiViewName.FunctionView);
		}
	}

	protected override bool OnClear()
	{
		if (CheckStreamingCompletedTimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckStreamingCompletedTimerId);
			CheckStreamingCompletedTimerId = null;
		}
		return true;
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.WorldMapView, CanOpenView, "WorldMapController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.WorldMapView, CanOpenView);
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		if (WorldMapModel.Instance.LevelEventDisableFlag)
		{
			GenericPromptController.Instance.ShowPromptByCode("DisableMapView");
			return false;
		}
		if (!FunctionModel.Instance.IsOpen(10015))
		{
			ScrollingTipsController.Instance.ShowTipsById("PhantomLock");
			return false;
		}
		if (FunctionModel.Instance.IsLockByBehaviorTree(10015))
		{
			ScrollingTipsController.Instance.ShowTipsById("UnableSystem");
			return false;
		}
		return true;
	}

	private void OnWorldDone()
	{
		CheckAndRequestLastBigSceneInfo();
	}

	public void FocusNearestTargetOnWorldMap(QueryNearestTeleporterResult result)
	{
		int value = result.Info?.MarkId ?? result.TargetMarkId;
		EMarkType markType = result.Info?.MarkType ?? result.TargetMarkType;
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = value,
			MarkType = markType
		};
		OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	private void CheckAndRequestLastBigSceneInfo()
	{
		int num = WorldMapModel.Instance.LastBigSceneMiniMapInfo?.InstanceDungeonId ?? 0;
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (MapModel.Instance.CurrentInWorld)
		{
			WorldMapModel.Instance.LastBigSceneMiniMapInfo = null;
		}
		else if (WorldMapModel.Instance.InstIsType(instanceId, (InstanceType)1, (EDungeonSubType)12) || WorldMapModel.Instance.InstIsType(instanceId, (InstanceType)6, (EDungeonSubType)12))
		{
			WorldMapModel.Instance.LastBigSceneMiniMapInfo = null;
		}
		else if (num != instanceId)
		{
			RequestLastBigSceneMiniMapInfo(instanceId);
		}
	}

	private void RequestLastBigSceneMiniMapInfo(int dungeonId)
	{
		LastBigSceneMiniMapInfoRequest val = LastBigSceneMiniMapInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)19748, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			LastBigSceneMiniMapInfoResponse val2 = (LastBigSceneMiniMapInfoResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 19672);
			}
			LastBigSceneMiniMapInfo lastBigSceneMiniMapInfo = new LastBigSceneMiniMapInfo
			{
				InstanceDungeonId = dungeonId,
				Position = Vector.Create((double)val2.PosX, (double)val2.PosY, (double)val2.PosZ)
			};
			WorldMapModel.Instance.LastBigSceneMiniMapInfo = lastBigSceneMiniMapInfo;
		}), 0);
	}

	public void SkipToExploreAreaDetailView(int areaId, EExploreType? exploreType = null)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			EventSystem.Instance.Emit(EEventName.OpenExploreAreaDetailViewFromMap, areaId, exploreType);
			return;
		}
		WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
		worldMapViewOpenParams.MarkId = null;
		worldMapViewOpenParams.MarkType = EMarkType.None;
		worldMapViewOpenParams.SkipToExploreAreaDetailView = new int[2]
		{
			areaId,
			((int?)exploreType).GetValueOrDefault()
		};
		WorldMapViewOpenParams data = worldMapViewOpenParams;
		OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
	}

	public void StartListenChildQuestNodeStatusChangedAndOpenWorldMap(int questId)
	{
		WorldMapModel.Instance.PendingOpenWorldMapQuestId = questId;
		if (!EventSystem.Instance.Has(EEventName.AfterLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(OnChildQuestNodeStatusChanged)))
		{
			EventSystem.Instance.Add<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(EEventName.AfterLogicTreeChildQuestNodeStatusChange, OnChildQuestNodeStatusChanged);
		}
	}

	private void OnChildQuestNodeStatusChanged(GeneralContext context, ChildQuestNodeStatus _2, ChildQuestNodeStatus _3)
	{
		int? pendingOpenWorldMapQuestId = WorldMapModel.Instance.PendingOpenWorldMapQuestId;
		if (!pendingOpenWorldMapQuestId.HasValue)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)87, "【疑难杂症】地图聚焦行为->任务id被提前清空了", new ReadOnlySpan<(string, object)>(("questId", (object)pendingOpenWorldMapQuestId)));
			EventSystem.Instance.Remove(EEventName.AfterLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(OnChildQuestNodeStatusChanged));
		}
		else
		{
			if (!(context is GeneralLogicTreeContext { TreeConfigId: var treeConfigId }) || treeConfigId != WorldMapModel.Instance.PendingOpenWorldMapQuestId)
			{
				return;
			}
			EventSystem.Instance.Remove(EEventName.AfterLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus>(OnChildQuestNodeStatusChanged));
			int questIdValue = WorldMapModel.Instance.PendingOpenWorldMapQuestId.Value;
			WorldMapModel.Instance.PendingOpenWorldMapQuestId = null;
			QuestMarkCreateInfo markByQuestId = MapModel.Instance.GetMarkByQuestId(questIdValue);
			if (markByQuestId == null)
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)87, "地图聚焦行为失败->任务仍没有创建标记", new ReadOnlySpan<(string, object)>(("questId", (object)questIdValue)));
				return;
			}
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = markByQuestId.MarkId,
				MarkType = markByQuestId.MarkType
			};
			OpenView(EOpenMapType.Other, isBattleViewOpen: false, data, (bool success, int viewId) =>
			{
				EventSystem.Instance.Emit(EEventName.WorldMapOpenedForQuestMapFocus, questIdValue);
			});
		}
	}

	private void OnCsNotifyOpenWorldMapView(EMarkType markType, int markId, bool isNotFocusTween)
	{
		WorldMapViewOpenParams param = new WorldMapViewOpenParams
		{
			MarkType = markType,
			MarkId = markId,
			OpenFogId = 0,
			IsNotFocusTween = isNotFocusTween
		};
		UiManager.Instance.OpenView(EUiViewName.WorldMapView, param);
	}

	public void RequestNavigationFindPath(Vector startPos, Vector endPos, int mapId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		NavigationFindPathRequest val = NavigationFindPathRequest.Create();
		val.StartPos = new Vector
		{
			X = (float)startPos.X,
			Y = (float)startPos.Y,
			Z = (float)startPos.Z
		};
		val.EndPos = new Vector
		{
			X = (float)endPos.X,
			Y = (float)endPos.Y,
			Z = (float)endPos.Z
		};
		val.MapId = mapId;
		Net.Instance.Call((ERequestMessageId)16057, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			NavigationFindPathResponse val2 = (NavigationFindPathResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20196);
			}
		}), 0);
	}

	public void EnableWorldNavigationDebug(bool isEnable)
	{
		WorldNavigation.SetEnableDebug(isEnable);
	}

	public void OpenExtraUi(EWorldMapExtraUiPanelName panelName, IWorldMapViewOpenParams mapOpenParam, object? param = null)
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.WorldMapView))
		{
			EventSystem.Instance.Emit(EEventName.OpenExtraUiFromMap, panelName, param);
			EventSystem.Instance.Emit(EEventName.WorldMapNavigate, new NavigateMark
			{
				MarkId = mapOpenParam.MarkId.Value,
				MarkType = mapOpenParam.MarkType,
				Focal = false,
				FocusTween = false
			});
		}
		else
		{
			OpenView(EOpenMapType.Other, isBattleViewOpen: false, mapOpenParam);
		}
	}

	public static WorldMapController GetOrCreateInstance()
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
		_Instance = new WorldMapController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WorldMapController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
