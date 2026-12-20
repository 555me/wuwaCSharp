using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Scene;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.QuestNew.Controller;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Render.Effect.PostProcess;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update;
using Google.Protobuf;

[TickController(0)]
public class QuestNewController : ControllerWithAssistantBase
{
	private enum EAssistantType
	{
		GuideLine,
		Track,
		GuideEffect,
		DailyQuest
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Action _003C_003E9__68_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__78_1;

		public static Action<int> _003C_003E9__78_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__79_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__79_1;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__92_0;

		public static TTimerAction _003C_003E9__94_0;

		public static Action<IMessage?, CallbackStatus?> _003C_003E9__105_0;

		internal void _003COnQuestFinishListNotify_003Eb__68_0()
		{
			Instance.TryChangeTrackedQuest2(null);
		}

		internal void _003COnQuestGiveUpNotify_003Eb__78_0(int questId)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			QuestReadyForGiveUpRequest val = new QuestReadyForGiveUpRequest();
			val.QuestId = questId;
			Net.Instance.Call((ERequestMessageId)23670, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				QuestReadyForGiveUpResponse val2 = (QuestReadyForGiveUpResponse)msg;
				if (val2 != null && (int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22689);
				}
			}), 0);
		}

		internal void _003COnQuestGiveUpNotify_003Eb__78_1(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestReadyForGiveUpResponse val = (QuestReadyForGiveUpResponse)msg;
			if (val != null && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 22689);
			}
		}

		internal void _003COnPlotSequenceEnd_003Eb__79_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			RecallQuestReadyForGiveUpResponse val = (RecallQuestReadyForGiveUpResponse)msg;
			if (val != null && (int)val.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorId, 18020);
			}
		}

		internal void _003COnPlotSequenceEnd_003Eb__79_1(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestReadyForGiveUpResponse val = (QuestReadyForGiveUpResponse)msg;
			if (val != null && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 22689);
			}
		}

		internal void _003CRequestSetFocusModeDeterCondition_003Eb__92_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			SetFocusModeDeterCondResponse val = (SetFocusModeDeterCondResponse)msg;
			if (val != null && (int)val.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorCode, 26709);
			}
		}

		internal void _003COnStartSetQuestFocusNotify_003Eb__94_0(float _)
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.QuestFocusMode);
		}

		internal void _003CRequestQuestNpcMoveOver_003Eb__105_0(IMessage? msg, CallbackStatus? _)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestNpcMoveOverResponse val = (QuestNpcMoveOverResponse)msg;
			if (val != null && (int)val.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val.ErrorId, 18703);
			}
		}
	}

	private readonly float ShowQuestRangeFailWarningTime = 300f;

	private const string TIPS_NAME = "QuestRangeFailWarning";

	private static QuestNewController? _Instance;

	private QuestRedDotNotify CachedRedDotNotify { get; set; }

	public bool IsHardBattleSwitchRequesting { get; private set; }

	public long QuestRangeFailWarningTreeId { get; set; }

	private bool IsHidingQuestRangeFailWarning { get; set; }

	private float HidingQuestRangeFialWarningTime { get; set; }

	private bool IsShowingQuestRangeFailWarning { get; set; }

	private float ShowQuestRangeFialWarningTime { get; set; }

	private bool IsShowQuestRangeFailWarning { get; set; }

	private float StartShowQuestRangeFialWarningTime { get; set; }

	private TimerHandle? DelayTimerHandle { get; set; }

	private int? VideoResourceDownloadTriggerId { get; set; }

	private bool? IsReportDownloadNotEnoughSpace { get; set; }

	public static QuestNewController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		base.OnRegisterNetEvent();
		Net.Instance.Register((ENotifyMessageId)26332, (Action<IMessage, CallbackStatus>)OnQuestListNotify);
		Net.Instance.Register((ENotifyMessageId)28423, (Action<IMessage, CallbackStatus>)OnQuestReadyListNotify);
		Net.Instance.Register((ENotifyMessageId)24932, (Action<IMessage, CallbackStatus>)OnQuestShowListNotify);
		Net.Instance.Register((ENotifyMessageId)18240, (Action<IMessage, CallbackStatus>)QuestStateUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23933, (Action<IMessage, CallbackStatus>)OnQuestFinishListNotify);
		Net.Instance.Register((ENotifyMessageId)17670, (Action<IMessage, CallbackStatus>)OnQuestRedDotNotify);
		Net.Instance.Register((ENotifyMessageId)19460, (Action<IMessage, CallbackStatus>)OnBtRangeFailWarningNotify);
		Net.Instance.Register((ENotifyMessageId)17604, (Action<IMessage, CallbackStatus>)OnBtCancelRangeFailWarningNotify);
		Net.Instance.Register((ENotifyMessageId)20591, (Action<IMessage, CallbackStatus>)OnQuestGiveUpNotify);
		Net.Instance.Register((ENotifyMessageId)19641, (Action<IMessage, CallbackStatus>)OnWaitQuestConfirmResourceNotify);
		Net.Instance.Register((ENotifyMessageId)25402, (Action<IMessage, CallbackStatus>)OnStartSetQuestFocusNotify);
		Net.Instance.Register((ENotifyMessageId)26999, (Action<IMessage, CallbackStatus>)OnQuestFocusInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22125, (Action<IMessage, CallbackStatus>)OnHardBattleSwitchNotify);
		Net.Instance.Register((ENotifyMessageId)19770, (Action<IMessage, CallbackStatus>)OnQuestLockInfoNotify);
		Net.Instance.Register((ENotifyMessageId)19399, (Action<IMessage, CallbackStatus>)OnInteractQuestSuspendEntityNotify);
		Net.Instance.Register((ENotifyMessageId)20024, (Action<IMessage, CallbackStatus>)OnResetQuestFocusModeNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		base.OnUnRegisterNetEvent();
		Net.Instance.UnRegister((ENotifyMessageId)26332);
		Net.Instance.UnRegister((ENotifyMessageId)28423);
		Net.Instance.UnRegister((ENotifyMessageId)24932);
		Net.Instance.UnRegister((ENotifyMessageId)18240);
		Net.Instance.UnRegister((ENotifyMessageId)23933);
		Net.Instance.UnRegister((ENotifyMessageId)19460);
		Net.Instance.UnRegister((ENotifyMessageId)17604);
		Net.Instance.UnRegister((ENotifyMessageId)20591);
		Net.Instance.UnRegister((ENotifyMessageId)19641);
		Net.Instance.UnRegister((ENotifyMessageId)25402);
		Net.Instance.UnRegister((ENotifyMessageId)26999);
		Net.Instance.UnRegister((ENotifyMessageId)22125);
		Net.Instance.UnRegister((ENotifyMessageId)19770);
		Net.Instance.UnRegister((ENotifyMessageId)19399);
		Net.Instance.UnRegister((ENotifyMessageId)20024);
	}

	protected override bool OnInit()
	{
		((ControllerBase)this).InitTickOptimize(30, -1);
		return base.OnInit();
	}

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeWakeUp, (Action)OnGeneralLogicTreeWakeUp);
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, AreaChanged);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.TsWorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotSequenceEnd);
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.QuestView, CanOpenView, "QuestNewController.CanOpenView");
		VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).SetDownloadFinishCallBack((Action<EVideoResSizeType>)OnQuestVideoResourceDownloadFinish);
		VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).SetDownloadFinishCallBack((Action<EVideoResSizeType>)OnQuestVideoResourceDownloadFinish);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeWakeUp, (Action)OnGeneralLogicTreeWakeUp);
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(OnQuestStateChange));
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(AreaChanged));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.TsWorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotSequenceEnd));
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.QuestView, CanOpenView);
		base.OnRemoveEvents();
	}

	protected override void OnTick(float delta)
	{
		if (!GeneralLogicTreeModel.Instance.IsWakeUp)
		{
			return;
		}
		GetAssistant<GuideLineAssistant>(EAssistantType.GuideLine)?.Tick(delta);
		GetAssistant<GuideEffectAssistant>(EAssistantType.GuideEffect)?.UpdateQuestGuideEffect(delta);
		if (IsHidingQuestRangeFailWarning)
		{
			HidingQuestRangeFialWarningTime += delta;
			double num = MathUtils.Instance.SafeDivide((double)(ShowQuestRangeFailWarningTime - HidingQuestRangeFialWarningTime), (double)ShowQuestRangeFailWarningTime);
			num = MathUtils.Instance.Clamp(num, 0.0, 1.0);
			SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, (float)num);
			if (HidingQuestRangeFialWarningTime > ShowQuestRangeFailWarningTime)
			{
				SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, 0f);
				IsHidingQuestRangeFailWarning = false;
			}
		}
		if (IsShowingQuestRangeFailWarning)
		{
			ShowQuestRangeFialWarningTime += delta;
			double num2 = MathUtils.Instance.SafeDivide((double)ShowQuestRangeFialWarningTime, (double)ShowQuestRangeFailWarningTime);
			num2 = MathUtils.Instance.Clamp(num2, 0.0, 1.0);
			SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, (float)num2);
			if (ShowQuestRangeFialWarningTime > ShowQuestRangeFailWarningTime)
			{
				SceneEffectStateManager.Instance.SetSceneEffectState(ESceneEffectStateType.AirWall, 1f);
				IsShowingQuestRangeFailWarning = false;
			}
		}
		if (IsShowQuestRangeFailWarning)
		{
			StartShowQuestRangeFialWarningTime += delta;
			int num3 = ConfigCommonParamById.GetIntConfig("CloseQuestRangeFailWarningTime") ?? 30000;
			if (StartShowQuestRangeFialWarningTime > (float)num3)
			{
				HideCancelRangeFailWaringEffect();
			}
		}
	}

	protected override void RegisterAssistant()
	{
		AddAssistant(0, new GuideLineAssistant(new _003C_003Ez__ReadOnlyArray<BtType>(new BtType[2]
		{
			(BtType)1,
			(BtType)5
		})));
		AddAssistant(1, new QuestTrackAssistant());
		AddAssistant(2, new GuideEffectAssistant());
		AddAssistant(3, new DailyQuestAssistant());
	}

	private T GetAssistant<T>(EAssistantType type) where T : class
	{
		if (!Assistants.TryGetValue((int)type, out ControllerAssistantBase value))
		{
			return null;
		}
		return value as T;
	}

	public void AddQuestTraceEffect(int questId, float showTime, int splineEntityId)
	{
		GetAssistant<GuideEffectAssistant>(EAssistantType.GuideEffect)?.AddQuestTraceEffect(questId, showTime, splineEntityId);
	}

	public void RemoveQuestTraceEffect(int questId, int splineEntityId)
	{
		GetAssistant<GuideEffectAssistant>(EAssistantType.GuideEffect)?.RemoveQuestTraceEffect(questId, splineEntityId);
	}

	public void ClearQuestTraceEffect(int questId)
	{
		GetAssistant<GuideEffectAssistant>(EAssistantType.GuideEffect)?.ClearQuestTraceEffect(questId);
	}

	private void OnGeneralLogicTreeWakeUp()
	{
		GetAssistant<QuestTrackAssistant>(EAssistantType.Track)?.RefreshCurTrackQuest();
		GetAssistant<DailyQuestAssistant>(EAssistantType.DailyQuest)?.CreateMarksOnWakeUp();
		if (CachedRedDotNotify != null)
		{
			OnQuestRedDotNotify((IMessage?)(object)CachedRedDotNotify, null);
			CachedRedDotNotify = null;
		}
	}

	private void OnQuestListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		QuestListNotify val = (QuestListNotify)msg;
		List<QuestListItem> list = new List<QuestListItem>();
		foreach (QuestInfo quest in val.Quests)
		{
			Log.Instance.Info((ELogModule)106, (ELogAuthor)19, "上线下发进行中的任务", new ReadOnlySpan<(string, object)>(("任务id", (object)quest.QuestId)));
			list.Add(new QuestListItem
			{
				QuestId = quest.QuestId,
				State = quest.Status,
				UpdateReason = EQuestStatusUpdateReason.ReLogin
			});
		}
		HandleQuestListNotify(list);
	}

	private void OnQuestReadyListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		QuestReadyListNotify val = (QuestReadyListNotify)msg;
		int mapTrackQuestId = GetMapTrackQuestId();
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (int item in val.QuestId)
		{
			Log.Instance.Info((ELogModule)106, (ELogAuthor)19, "下发可接任务", new ReadOnlySpan<(string, object)>(("任务id", (object)item)));
			if (instance.GetQuest(item) != null)
			{
				continue;
			}
			IQuest questConfig = instance.GetQuestConfig(item);
			if (questConfig == null)
			{
				continue;
			}
			IAddInteractOption addInteractOption = questConfig.AddInteractOption;
			if (addInteractOption == null)
			{
				continue;
			}
			if (mapTrackQuestId == item)
			{
				instance.AddQuest(item)?.UpdateState((QuestState)1, EQuestStatusUpdateReason.ReLogin);
				continue;
			}
			int entityAreaId = WorldMapModel.Instance.GetEntityAreaId(addInteractOption.EntityId);
			int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(entityAreaId);
			int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
			int levelOneAreaId2 = AreaConfig.Instance.GetLevelOneAreaId(currentAreaId);
			if (levelOneAreaId == 0 || levelOneAreaId2 == 0 || levelOneAreaId == levelOneAreaId2)
			{
				instance.AddQuest(item)?.UpdateState((QuestState)1, EQuestStatusUpdateReason.ReLogin);
			}
			else
			{
				instance.AddCanAcceptQuest(item);
			}
		}
	}

	private void OnWorldDone()
	{
		AreaChanged(null, 0);
	}

	private void AreaChanged(int? preAreaId, int curAreaId)
	{
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		int levelOneAreaId = AreaConfig.Instance.GetLevelOneAreaId(currentAreaId);
		if (levelOneAreaId == 0)
		{
			return;
		}
		int mapTrackQuestId = GetMapTrackQuestId();
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (var (num2, flag2) in instance.GetCanAcceptQuest())
		{
			if (!flag2 || !instance.TryGetCanAcceptQuestLevelOneAreaId(num2, out var levelOneAreaId2))
			{
				continue;
			}
			if (levelOneAreaId2 == levelOneAreaId || mapTrackQuestId == num2)
			{
				if (instance.GetQuest(num2) == null)
				{
					instance.AddQuest(num2)?.UpdateState((QuestState)1, EQuestStatusUpdateReason.ReLogin);
				}
			}
			else
			{
				instance.RemoveQuest(num2);
			}
		}
	}

	private int GetMapTrackQuestId()
	{
		int result = 0;
		TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
		if (curTrackMark != null && MapModel.Instance.GetMark(curTrackMark.MarkType, curTrackMark.MarkId) is QuestMarkCreateInfo questMarkCreateInfo)
		{
			result = (int)questMarkCreateInfo.TreeId;
		}
		return result;
	}

	private void OnQuestShowListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestShowListNotify val = (QuestShowListNotify)msg;
		foreach (var (num2, _) in QuestNewModel.Instance.GetPreShowQuests())
		{
			if (!val.QuestId.Contains(num2))
			{
				QuestNewModel.Instance.RemovePreShowQuest(num2);
			}
		}
		foreach (int item in val.QuestId)
		{
			Log.Instance.Info((ELogModule)106, (ELogAuthor)19, "下发提前显示的任务", new ReadOnlySpan<(string, object)>(("任务id", (object)item)));
			QuestNewModel.Instance.AddPreShowQuest(item);
		}
	}

	private void OnQuestFinishListNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestFinishListNotify val = (QuestFinishListNotify)msg;
		HandleFinishListNotify(new FinishListNotifyData
		{
			QuestIds = new List<int>((IEnumerable<int>)val.QuestId),
			EmitEventName = EEventName.OnQuestFinishListNotify,
			TryChangeTrackedQuest = () =>
			{
				Instance.TryChangeTrackedQuest2(null);
			}
		});
		EventSystem.Instance.Emit(EEventName.OnNormalQuestFinishListNotify);
	}

	private void QuestStateUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		QuestStateUpdateNotify val = (QuestStateUpdateNotify)msg;
		HandleQuestStateUpdate(new QuestStateUpdateData
		{
			QuestId = val.QuestId,
			State = val.State,
			UpdateReason = EQuestStatusUpdateReason.NotifyChange
		});
	}

	public ESetTrackResult RequestTrackQuest(int questId, bool bTrack, ERequestTrackOperate operate, ESetTrackReason reason = ESetTrackReason.None, Action? finishCallback = null)
	{
		return GetAssistant<QuestTrackAssistant>(EAssistantType.Track)?.RequestTrackQuest(questId, bTrack, operate, reason, finishCallback) ?? ESetTrackResult.QuestNotExist;
	}

	public void TryTrackAndOpenWorldMap(int questId)
	{
		if (!QuestNewModel.Instance.IsTrackingQuest(questId))
		{
			RequestTrackQuest(questId, bTrack: true, ERequestTrackOperate.Auto, ESetTrackReason.None, OpenWorldMapView);
		}
		else
		{
			OpenWorldMapView();
		}
		void OpenWorldMapView()
		{
			int? markId = QuestNewModel.Instance?.TryGetMapMarkIdByQuestId(questId);
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = markId,
				MarkType = EMarkType.Quest,
				OpenFogId = 0
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		}
	}

	public bool TryChangeTrackedQuest(int newQuestId)
	{
		return Instance.GetAssistant<QuestTrackAssistant>(EAssistantType.Track)?.TryChangeTrackedQuest(newQuestId) ?? false;
	}

	public bool TryChangeTrackedQuest2(int? newQuestId)
	{
		return Instance.GetAssistant<QuestTrackAssistant>(EAssistantType.Track)?.TryChangeTrackedQuest2(newQuestId) ?? false;
	}

	private bool CanOpenView(EUiViewName viewName, object o)
	{
		return FunctionModel.Instance.IsOpen(10004);
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason reason)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null)
		{
			return;
		}
		Nullable questTypeConfig = QuestNewConfig.Instance.GetQuestTypeConfig((int)quest.Type);
		if (!questTypeConfig.HasValue)
		{
			return;
		}
		QuestType value = questTypeConfig.Value;
		if (!value.NeedRedDot || reason != EQuestStatusUpdateReason.NotifyChange)
		{
			return;
		}
		if ((int)state != 2)
		{
			if (state - 3 <= 1)
			{
				RedDotRequest(questId, EQuestRedDotOperate.Delete);
			}
		}
		else
		{
			RedDotRequest(questId, EQuestRedDotOperate.Add);
		}
	}

	private void OnQuestRedDotNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestRedDotNotify val = (QuestRedDotNotify)msg;
		if (!GeneralLogicTreeModel.Instance.IsWakeUp)
		{
			CachedRedDotNotify = val;
			return;
		}
		foreach (int item in val.QuestId)
		{
			QuestNewModel.Instance.SetQuestRedDot(item, bAdd: true);
		}
	}

	private void OnBtRangeFailWarningNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		BtRangeFailWarningNotify val = (BtRangeFailWarningNotify)msg;
		QuestRangeFailWarningTreeId = MathUtils.Instance.LongToBigInt(val.TreeIncId);
		IsHidingQuestRangeFailWarning = false;
		IsShowingQuestRangeFailWarning = true;
		IsShowQuestRangeFailWarning = true;
		ShowQuestRangeFialWarningTime = 0f;
		StartShowQuestRangeFialWarningTime = 0f;
		EUiViewName? viewNameByPromptId = GenericPromptController.Instance.GetViewNameByPromptId("QuestRangeFailWarning");
		if (viewNameByPromptId.HasValue && !UiManager.Instance.IsViewOpen(viewNameByPromptId.Value))
		{
			GenericPromptController.Instance.ShowPromptByCode("QuestRangeFailWarning");
		}
	}

	private void OnQuestGiveUpNotify(IMessage? __msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestGiveUpNotify val = (QuestGiveUpNotify)__msg;
		HandleGiveUpNotify(val.QuestId, val.TreeIncId, (IReadOnlyList<long>)val.FlowIncIds, (int questId) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			QuestReadyForGiveUpRequest val2 = new QuestReadyForGiveUpRequest();
			val2.QuestId = questId;
			Net.Instance.Call((ERequestMessageId)23670, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				QuestReadyForGiveUpResponse val3 = (QuestReadyForGiveUpResponse)msg;
				if (val3 != null && (int)val3.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22689);
				}
			}), 0);
		}, "任务结束打断剧情");
	}

	private void OnPlotSequenceEnd(PlotResultInfo plotResultInfo)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (!QuestNewModel.Instance.IsServerNotifyEnd)
		{
			return;
		}
		QuestNewModel.Instance.IsServerNotifyEnd = false;
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			RecallQuestReadyForGiveUpRequest val = new RecallQuestReadyForGiveUpRequest
			{
				RecallQuestId = QuestNewModel.Instance.ServerNotifyEndQuestId
			};
			Net.Instance.Call((ERequestMessageId)27176, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				RecallQuestReadyForGiveUpResponse val3 = (RecallQuestReadyForGiveUpResponse)msg;
				if (val3 != null && (int)val3.ErrorId != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorId, 18020);
				}
			}), 0);
			return;
		}
		QuestReadyForGiveUpRequest val2 = new QuestReadyForGiveUpRequest
		{
			QuestId = QuestNewModel.Instance.ServerNotifyEndQuestId
		};
		Net.Instance.Call((ERequestMessageId)23670, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestReadyForGiveUpResponse val3 = (QuestReadyForGiveUpResponse)msg;
			if (val3 != null && (int)val3.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 22689);
			}
		}), 0);
	}

	private void OnBtCancelRangeFailWarningNotify(IMessage? msg, CallbackStatus? status)
	{
		if (IsShowQuestRangeFailWarning)
		{
			HideCancelRangeFailWaringEffect();
		}
	}

	public void HideCancelRangeFailWaringEffect()
	{
		IsHidingQuestRangeFailWarning = true;
		IsShowingQuestRangeFailWarning = false;
		HidingQuestRangeFialWarningTime = 0f;
		QuestRangeFailWarningTreeId = 0L;
		IsShowQuestRangeFailWarning = false;
	}

	public void RedDotRequest(int questId, EQuestRedDotOperate operate)
	{
		QuestRedDotRequest val = QuestRedDotRequest.Create();
		val.QuestId = questId;
		val.Operate = (int)operate;
		Net.Instance.Call((ERequestMessageId)21613, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestRedDotResponse val2 = (QuestRedDotResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 20515);
			}
			QuestNewModel.Instance.SetQuestRedDot(questId, operate == EQuestRedDotOperate.Add);
		}), 0);
	}

	public bool IsTrackPositionOutFailRange(Vector position)
	{
		Quest curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		if (curTrackedQuest == null || !curTrackedQuest.TreeId.HasValue)
		{
			return false;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(curTrackedQuest.TreeId.Value);
		if (behaviorTree == null)
		{
			return false;
		}
		QuestFailedBehaviorNode processingFailedNode = behaviorTree.GetProcessingFailedNode();
		if (processingFailedNode == null || processingFailedNode.NeedRequiresSecondConfirmation)
		{
			return false;
		}
		return processingFailedNode.IsOutFailRange(position);
	}

	private void OnWaitQuestConfirmResourceNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		WaitQuestConfirmResourceNotify val = (WaitQuestConfirmResourceNotify)msg;
		QuestNewModel instance = QuestNewModel.Instance;
		Log.Instance.Info((ELogModule)107, (ELogAuthor)39, "WaitQuestConfirmResource", new ReadOnlySpan<(string, object)>(("LackResourceQuestIds", (object)string.Join(",", (IEnumerable<int>)val.LackResourceQuestIds))));
		if (!instance.QuestVideoResourceDownloadFinished)
		{
			instance.IsLackQuestVideoResource = val.LackResourceQuestIds.Count != 0;
		}
	}

	public void SetVideoResourceDownloadTriggerId(int questId)
	{
		VideoResourceDownloadTriggerId = questId;
	}

	public void SetIsReportDownloadNotEnoughSpace(bool result)
	{
		IsReportDownloadNotEnoughSpace = result;
	}

	private void OnQuestVideoResourceDownloadFinish(EVideoResSizeType resType)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		switch (playerGender)
		{
		case EPlayerGender.Male:
			if ((int)resType == 4)
			{
				QuestNewModel.Instance.IsLackQuestVideoResource = false;
				QuestNewModel.Instance.QuestVideoResourceDownloadFinished = true;
				EventSystem.Instance.Emit(EEventName.UpdateQuestListAndDetails);
			}
			break;
		case EPlayerGender.Female:
			if ((int)resType == 3)
			{
				QuestNewModel.Instance.IsLackQuestVideoResource = false;
				QuestNewModel.Instance.QuestVideoResourceDownloadFinished = true;
				EventSystem.Instance.Emit(EEventName.UpdateQuestListAndDetails);
			}
			break;
		}
		if ((int)resType == 4 || (int)resType == 3)
		{
			DownloadVideoResLogData downloadVideoResLogData = new DownloadVideoResLogData();
			downloadVideoResLogData.i_task_id = VideoResourceDownloadTriggerId.GetValueOrDefault();
			downloadVideoResLogData.b_if_storage_alert = IsReportDownloadNotEnoughSpace == true;
			downloadVideoResLogData.i_role_id = ((playerGender != EPlayerGender.Female) ? 1 : 2);
			if ((int)resType == 3)
			{
				downloadVideoResLogData.i_resource_type = 2;
				(double, double, double, bool) reportLogData = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).GetReportLogData();
				double item = reportLogData.Item1;
				double item2 = reportLogData.Item2;
				double item3 = reportLogData.Item3;
				bool item4 = reportLogData.Item4;
				downloadVideoResLogData.i_peak_speed = (int)item;
				downloadVideoResLogData.i_resource_size = item2;
				downloadVideoResLogData.i_download_time = (int)item3;
				downloadVideoResLogData.b_if_storage_alert = item4;
				downloadVideoResLogData.i_download_status = 1;
			}
			else
			{
				downloadVideoResLogData.i_resource_type = 1;
				(double, double, double, bool) reportLogData2 = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).GetReportLogData();
				double item5 = reportLogData2.Item1;
				double item6 = reportLogData2.Item2;
				double item7 = reportLogData2.Item3;
				bool item8 = reportLogData2.Item4;
				downloadVideoResLogData.i_peak_speed = (int)item5;
				downloadVideoResLogData.i_resource_size = item6;
				downloadVideoResLogData.i_download_time = (int)item7;
				downloadVideoResLogData.b_if_storage_alert = item8;
				downloadVideoResLogData.i_download_status = 1;
			}
			LogReportController.Instance.LogReport(downloadVideoResLogData);
		}
	}

	public void ConfirmQuestResourceRequest(int questId, Action callback = null)
	{
		ConfirmQuestResourceRequest val = ConfirmQuestResourceRequest.Create();
		val.QuestIds.Add(questId);
		Net.Instance.Call((ERequestMessageId)16007, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			ConfirmQuestResourceResponse val2 = (ConfirmQuestResourceResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorId != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 25509);
				}
				QuestNewModel.Instance.RemoveLackResourceQuest(questId);
				callback?.Invoke();
			}
		}), 0);
	}

	public void RequestHardBattleSwitch(bool isOpen, HardBattleChangeReason reason, int? questId = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (IsHardBattleSwitchRequesting)
		{
			return;
		}
		HardBattleSwitchRequest val = HardBattleSwitchRequest.Create();
		val.IsOpen = isOpen;
		val.Reason = reason;
		if (questId.HasValue)
		{
			val.QuestId = questId.Value;
			val.StepId = (QuestNewModel.Instance.GetQuest(questId.Value)?.GetCurrentActiveChildQuestNode()?.NodeId).GetValueOrDefault();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("isOpen", isOpen);
			buffer[1] = ("reason", reason);
			buffer[2] = ("questId", val.QuestId);
			buffer[3] = ("stepId", val.StepId);
			instance.Info((ELogModule)106, (ELogAuthor)120, "请求切换历战模式（有关联任务数据上报）", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("isOpen", isOpen);
			buffer2[1] = ("reason", reason);
			instance2.Info((ELogModule)106, (ELogAuthor)120, "请求切换历战模式(无关联任务数据上报)", (ReadOnlySpan<(string, object)>)buffer2);
		}
		IsHardBattleSwitchRequesting = true;
		Net.Instance.Call((ERequestMessageId)23386, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			IsHardBattleSwitchRequesting = false;
			QuestNewModel instance3 = QuestNewModel.Instance;
			HardBattleSwitchResponse val2 = (HardBattleSwitchResponse)(object)((msg is HardBattleSwitchResponse) ? msg : null);
			if (val2 == null)
			{
				instance3.SetHardBattleSwitchState(instance3.IsHardBattleModeEnabled);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				instance3.SetHardBattleSwitchState(instance3.IsHardBattleModeEnabled);
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25842);
			}
			else
			{
				instance3.SetHardBattleSwitchState(isOpen);
			}
		}), 0);
	}

	public void RequestSetQuestFocusMode(int questId, Action<bool> callback = null)
	{
		SetQuestFocusModeRequest val = SetQuestFocusModeRequest.Create();
		val.QuestId = questId;
		Net.Instance.Call((ERequestMessageId)27843, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Invalid comparison between Unknown and I4
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Invalid comparison between Unknown and I4
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			SetQuestFocusModeResponse val2 = (SetQuestFocusModeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					if ((int)val2.ErrorCode == 500058 || (int)val2.ErrorCode == 2600058 || (int)val2.ErrorCode == 2600059 || (int)val2.ErrorCode == 2600063)
					{
						string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(val2.ErrorCode);
						ScrollingTipsController.Instance.ShowTipsByText(textByErrorId);
					}
					else
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20100);
					}
				}
				callback?.Invoke(obj: false);
			}
		}), 0);
	}

	public void RequestCancelQuestFocusMode(int questId, Action callback)
	{
		CancelQuestFocusModeRequest val = CancelQuestFocusModeRequest.Create();
		val.QuestId = questId;
		Net.Instance.Call((ERequestMessageId)16327, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			CancelQuestFocusModeResponse val2 = (CancelQuestFocusModeResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 28959);
				}
				callback?.Invoke();
			}
		}), 0);
	}

	public void RequestSetFocusModeDeterCondition(bool deterCond)
	{
		SetFocusModeDeterCondRequest val = SetFocusModeDeterCondRequest.Create();
		val.DeterCond = deterCond;
		Net.Instance.Call((ERequestMessageId)24904, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			SetFocusModeDeterCondResponse val2 = (SetFocusModeDeterCondResponse)msg;
			if (val2 != null && (int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26709);
			}
		}), 0);
	}

	public void RequestAcceptFocusWaitQuest(int questId, Action callback)
	{
		AcceptFocusWaitQuestRequest val = AcceptFocusWaitQuestRequest.Create();
		val.QuestId = questId;
		Net.Instance.Call((ERequestMessageId)23365, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			AcceptFocusWaitQuestResponse val2 = (AcceptFocusWaitQuestResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26709);
				}
				QuestNewModel.Instance.RemovePendingAcceptQuestOnFocusMode(questId);
				if (callback != null)
				{
					callback?.Invoke();
				}
			}
		}), 0);
	}

	private void OnStartSetQuestFocusNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		StartSetQuestFocusNotify val = (StartSetQuestFocusNotify)msg;
		QuestNewModel.Instance.SetFocusQuestId(val.FocusQuestId);
		if ((int)val.Reason == 1)
		{
			return;
		}
		LevelLoadingController.Instance.OpenLoading(ELoadingReason.QuestFocusMode, ELoadingPerform.VideoCenter, null, null, "Task_Focus_EnterFocusMode");
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val2 = _003C_003Ec._003C_003E9__94_0;
		if (val2 == null)
		{
			TTimerAction val3 = (float _) =>
			{
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.QuestFocusMode);
			};
			_003C_003Ec._003C_003E9__94_0 = val3;
			val2 = val3;
		}
		DelayTimerHandle = instance.Delay(val2, 5000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnHardBattleSwitchNotify(IMessage? msg, CallbackStatus? status)
	{
		HardBattleSwitchNotify val = (HardBattleSwitchNotify)(object)((msg is HardBattleSwitchNotify) ? msg : null);
		if (val != null)
		{
			QuestNewModel.Instance.SetHardBattleSwitchState(val.IsOpen);
		}
	}

	private void OnQuestFocusInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		QuestFocusInfoNotify notify = (QuestFocusInfoNotify)msg;
		QuestNewModel.Instance.SetFocusQuestId(notify.FocusQuestId);
		if (TimerSystem.Instance.Has(DelayTimerHandle))
		{
			TimerSystem.Instance.Remove(DelayTimerHandle);
		}
		DelayTimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.QuestFocusMode);
			if (notify.FocusQuestId != 0)
			{
				RequestTrackQuest(notify.FocusQuestId, bTrack: true, ERequestTrackOperate.Auto);
			}
			if (TimerSystem.Instance.Has(DelayTimerHandle))
			{
				TimerSystem.Instance.Remove(DelayTimerHandle);
			}
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	private void OnQuestLockInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuestLockInfoNotify val = (QuestLockInfoNotify)msg;
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (int allLockQuest in instance.GetAllLockQuests())
		{
			instance.LockQuestSuspendByOnline(allLockQuest, bSuspendByOnline: false);
		}
		foreach (QuestLockInfo questLockInfo in val.QuestLockInfos)
		{
			instance.AddQuestLockInfo(questLockInfo);
		}
	}

	private void OnInteractQuestSuspendEntityNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		InteractQuestSuspendEntityNotify val = (InteractQuestSuspendEntityNotify)msg;
		Quest quest = QuestNewModel.Instance.GetQuest(val.QuestId);
		if (quest != null)
		{
			string item = ConfigMultiTextLang.GetLocalTextNew("Text_TaskSuspendedInteractionDisabled_Text", (string)null)?.Replace("{0}", quest.Name) ?? "Text_TaskSuspendedInteractionDisabled_Text";
			GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
	}

	private void OnResetQuestFocusModeNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		ResetQuestFocusModeReason reason = ((ResetQuestFocusModeNotify)msg).Reason;
		string text;
		if ((int)reason != 0)
		{
			text = (((int)reason != 1) ? null : "Task_Focus_Tips04");
		}
		else
		{
			text = "Task_Focus_Tips03";
		}
		string text2 = text;
		if (text2 != null)
		{
			string item = ConfigMultiTextLang.GetLocalTextNew(text2, (string)null) ?? text2;
			GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
	}

	public static void HandleGiveUpNotify(int questId, long treeIncId, IReadOnlyList<long> flowIncIds, Action<int> sendReadyForGiveUpRequest, string reason)
	{
		long value = MathUtils.Instance.LongToBigInt(treeIncId);
		GeneralLogicTreeModel.Instance.GetBehaviorTree(value)?.StopCurrentActions();
		bool flag = false;
		long flowIncId = FlowController.Instance.GetFlowIncId();
		foreach (long flowIncId2 in flowIncIds)
		{
			if (flowIncId == flowIncId2)
			{
				flag = true;
				break;
			}
		}
		if (PlotModel.Instance.IsInPlot & flag)
		{
			FlowController.Instance.FinishFlow(reason);
			QuestNewModel.Instance.IsServerNotifyEnd = true;
			QuestNewModel.Instance.ServerNotifyEndQuestId = questId;
		}
		else
		{
			sendReadyForGiveUpRequest(questId);
		}
	}

	public static void HandleQuestListNotify(IReadOnlyList<QuestListItem> items)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		foreach (QuestListItem item in items)
		{
			Log.Instance.Info((ELogModule)106, (ELogAuthor)19, "上线下发任务", new ReadOnlySpan<(string, object)>(("任务id", (object)item.QuestId)));
			QuestNewModel.Instance.AddQuest(item.QuestId)?.UpdateState(item.State, item.UpdateReason);
		}
	}

	public static void HandleQuestStateUpdate(QuestStateUpdateData data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected I4, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("任务Id", data.QuestId);
		buffer[1] = ("StateId", data.State);
		instance.Info((ELogModule)106, (ELogAuthor)19, "任务状态更新", (ReadOnlySpan<(string, object)>)buffer);
		QuestState state = data.State;
		switch ((int)state)
		{
		case 0:
		case 1:
		case 2:
		{
			Quest quest2 = QuestNewModel.Instance.AddQuest(data.QuestId);
			if (quest2 == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("任务Id", data.QuestId);
				buffer2[1] = ("StateId", data.State);
				instance2.Error((ELogModule)106, (ELogAuthor)19, "任务状态更新时：任务不存在", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				quest2.UpdateState(data.State, data.UpdateReason);
			}
			break;
		}
		case 3:
			QuestNewModel.Instance.AddFinishedQuest(data.QuestId);
			QuestNewModel.Instance.GetQuest(data.QuestId)?.UpdateState(data.State, data.UpdateReason);
			break;
		case 4:
		{
			Quest? quest = QuestNewModel.Instance.GetQuest(data.QuestId);
			QuestNewModel.Instance.RemoveQuest(data.QuestId);
			quest?.UpdateState(data.State, data.UpdateReason);
			break;
		}
		}
		data.OnAfterUpdate?.Invoke();
	}

	public static void HandleFinishListNotify(FinishListNotifyData data)
	{
		foreach (int questId in data.QuestIds)
		{
			QuestNewModel.Instance.AddFinishedQuest(questId);
		}
		EventSystem.Instance.Emit(data.EmitEventName);
		data.TryChangeTrackedQuest?.Invoke();
	}

	public static void NotifyTraceQuestFromServer(int questId)
	{
		if (questId != 0)
		{
			QuestNewModel.Instance.SetQuestTrackState(questId, bTrack: true);
		}
	}

	public void RequestQuestNpcMoveOver(long creatureDataId)
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			RecallQuestController.Instance.RequestRecallQuestNpcMoveOver(creatureDataId);
			return;
		}
		QuestNpcMoveOverRequest val = QuestNpcMoveOverRequest.Create();
		val.EntityId = creatureDataId;
		Net.Instance.Call((ERequestMessageId)26829, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			QuestNpcMoveOverResponse val2 = (QuestNpcMoveOverResponse)msg;
			if (val2 != null && (int)val2.ErrorId != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorId, 18703);
			}
		}), 0);
	}

	public static QuestNewController GetOrCreateInstance()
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
		_Instance = new QuestNewController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static QuestNewController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
