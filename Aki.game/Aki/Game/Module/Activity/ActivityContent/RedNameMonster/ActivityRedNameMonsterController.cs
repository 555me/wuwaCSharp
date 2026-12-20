using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

[Controller(0)]
public class ActivityRedNameMonsterController : ActivityControllerBase
{
	private int ActivityId;

	private ActivityRedNameMonsterData? ActivityData;

	private bool PendingReturnToMap;

	private readonly HashSet<int> CompletedCyclePlayIds = new HashSet<int>();

	private static ActivityRedNameMonsterController? _Instance;

	private RedNameMonsterConfig RedNameConfig => RedNameMonsterConfig.Instance;

	private CreatureModel WorldModel => CreatureModel.Instance;

	public int MyActivityId => ActivityId;

	public ActivityRedNameMonsterData? MyActivityData => ActivityData;

	public static ActivityRedNameMonsterController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		int initialMapMarkId = RedNameMonsterUtil.GetInitialMapMarkId();
		if (initialMapMarkId <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", data.Id);
			buffer[1] = ("markId", initialMapMarkId);
			instance.Error((ELogModule)358, (ELogAuthor)107, "[OnOpenView] 打开红名活动地图失败：初始标记Id无效", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			ActivityData?.SetActivityUnlockSeen();
			ActivityController.Instance.RequestReadActivity(data);
			RedNameMonsterUtil.OpenActivityWorldMap(initialMapMarkId);
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		CompletedCyclePlayIds.Clear();
		return true;
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		ActivityData = new ActivityRedNameMonsterData();
		return ActivityData;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_HongmingBattleActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityRedNameMonsterSubView();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
		EventSystem.Instance.Add(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
		EventSystem.Instance.Add(EEventName.OnLevelPlayFirstNotify, (Delegate)new Action<int>(OnLevelPlayFirstNotify));
		EventSystem.Instance.Add(EEventName.OnInstancePassedListInit, (Action)OnInstancePassedListInit);
		EventSystem.Instance.Add(EEventName.OnInstanceFirstPass, (Delegate)new Action<int>(OnInstanceFirstPass));
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
		EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
		EventSystem.Instance.Remove(EEventName.OnLevelPlayFirstNotify, (Delegate)new Action<int>(OnLevelPlayFirstNotify));
		EventSystem.Instance.Remove(EEventName.OnInstancePassedListInit, (Action)OnInstancePassedListInit);
		EventSystem.Instance.Remove(EEventName.OnInstanceFirstPass, (Delegate)new Action<int>(OnInstanceFirstPass));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	public bool IsCycleCompleted(int playId)
	{
		return CompletedCyclePlayIds.Contains(playId);
	}

	public void RequestMonsterCycleState(int monsterId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RedNameConfig.TryGetRedNameMonsterConfig(monsterId);
		if (val.HasValue)
		{
			RequestCycleStates(new _003C_003Ez__ReadOnlySingleElementList<RedNameMonster>(val.Value));
		}
	}

	public void RequestAllMonsterCycleStates()
	{
		RequestCycleStates(RedNameConfig.GetAllMonsterConfig());
	}

	private void RequestCycleStates(IReadOnlyList<RedNameMonster> monsters)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayVarListRequest val = LevelPlayVarListRequest.Create();
		foreach (RedNameMonster monster in monsters)
		{
			RedNameMonster current = monster;
			Nullable configMark = MapConfig.Instance.GetConfigMark(current.MarkId);
			if (configMark.HasValue)
			{
				MapMark value = configMark.Value;
				if (value.MapId > 0)
				{
					LevelPlayVarQuery val2 = LevelPlayVarQuery.Create();
					value = configMark.Value;
					val2.InstId = value.MapId;
					val2.LevelPlayId = current.PlayId;
					val.LevelPlayVarQueries.Add(val2);
				}
			}
		}
		if (val.LevelPlayVarQueries.Count == 0)
		{
			return;
		}
		int ownerId = WorldModel.GetWorldOwner();
		Net.Instance.Call((ERequestMessageId)28710, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? message, CallbackStatus? _) =>
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			if (ownerId == WorldModel.GetWorldOwner())
			{
				LevelPlayVarListResponse val3 = (LevelPlayVarListResponse)(object)((message is LevelPlayVarListResponse) ? message : null);
				List<int> list = new List<int>();
				VarDefinePb val5 = default;
				foreach (RedNameMonster monster2 in monsters)
				{
					RedNameMonster current2 = monster2;
					int playId = current2.PlayId;
					list.Add(current2.Id);
					LevelPlayVarInfo val4 = null;
					if (val3 != null)
					{
						val3.LevelPlayVarInfos.TryGetValue(playId, ref val4);
					}
					if (val4 != null && (int)val4.ErrorCode == 0 && val4.Vars.TryGetValue("是否击杀怪物", ref val5) && val5.Boolean && RedNameMonsterUtil.GetMonsterCdLeftTime(current2.Id) > 0.0)
					{
						CompletedCyclePlayIds.Add(playId);
					}
					else
					{
						CompletedCyclePlayIds.Remove(playId);
					}
				}
				if (list.Count > 0)
				{
					EventSystem.Instance.Emit(EEventName.RedNameMonsterCycleRefresh, list.ToArray());
				}
			}
		}), 0);
	}

	private void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> varInfos)
	{
		ActivityData?.OnReceivePlayerVar(varInfos);
	}

	public void ShowEnterTips(int? monsterId, float? durationSeconds)
	{
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData != null && activityData.CheckIfInOpenTime() && !UiManager.Instance.IsViewOpen(EUiViewName.RedNameMonsterEnterTipsView))
		{
			RedNameMonsterUtil.ReportEnterBattle(monsterId.GetValueOrDefault());
			RedNameMonsterEnterTipsViewData param = new RedNameMonsterEnterTipsViewData
			{
				MonsterId = monsterId.GetValueOrDefault(),
				DurationSeconds = ((durationSeconds.HasValue && durationSeconds.GetValueOrDefault() > 0f) ? durationSeconds.Value : 3f)
			};
			UiManager.Instance.OpenView(EUiViewName.RedNameMonsterEnterTipsView, param);
		}
	}

	private void OnInstancePassedListInit()
	{
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData != null && activityData.CheckIfInOpenTime())
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	private void OnInstanceFirstPass(int instanceId)
	{
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData != null && activityData.CheckIfInOpenTime() && RedNameConfig.GetBossConfigByInstanceId(instanceId).HasValue)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	private void OnLevelPlayFirstNotify(int levelPlayId)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData == null || !activityData.IsUnLock())
		{
			return;
		}
		ActivityRedNameMonsterData? activityData2 = ActivityData;
		if (activityData2 == null || !activityData2.CheckIfInOpenTime() || !RedNameConfig.IsRedNameLevelPlay(levelPlayId))
		{
			return;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		Nullable monsterConfigByPlayId = RedNameConfig.GetMonsterConfigByPlayId(levelPlayId);
		if (monsterConfigByPlayId.HasValue)
		{
			IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameConfig.GetAllMonsterConfig();
			RedNameMonsterProgressTipsViewData redNameMonsterProgressTipsViewData = new RedNameMonsterProgressTipsViewData
			{
				ActivityId = ActivityId
			};
			RedNameMonster value = monsterConfigByPlayId.Value;
			redNameMonsterProgressTipsViewData.IconPath = value.IconPath;
			redNameMonsterProgressTipsViewData.FinishedCount = RedNameMonsterUtil.GetClearedPointCount();
			redNameMonsterProgressTipsViewData.TotalCount = allMonsterConfig.Count;
			redNameMonsterProgressTipsViewData.DurationSeconds = 3f;
			RedNameMonsterProgressTipsViewData viewData = redNameMonsterProgressTipsViewData;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.RedNameMonsterProgressTipsView, viewData);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnInstanceChange(int oldInstanceId, int newInstanceId)
	{
		bool flag = RedNameMonsterUtil.IsRedNameBossInstance(oldInstanceId);
		bool flag2 = RedNameMonsterUtil.IsRedNameBossInstance(newInstanceId);
		if (flag && !flag2)
		{
			PendingReturnToMap = true;
		}
	}

	private void OnWorldDone()
	{
		if (PendingReturnToMap)
		{
			PendingReturnToMap = false;
			int markId = RedNameMonsterUtil.GetInitialMapMarkId();
			Action runHandle = () =>
			{
				RedNameMonsterUtil.OpenActivityWorldMap(markId);
			};
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.None, ESplashScreenType.Other, runHandle);
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask);
		}
	}

	private void OnCrossDay()
	{
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData != null && activityData.CheckIfInOpenTime())
		{
			CompletedCyclePlayIds.Clear();
			EventSystem.Instance.Emit(EEventName.RedNameMonsterCycleRefresh, Array.Empty<int>());
		}
	}

	public static ActivityRedNameMonsterController GetOrCreateInstance()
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
		_Instance = new ActivityRedNameMonsterController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRedNameMonsterController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
