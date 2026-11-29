using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

[Controller(0)]
public class ActivityRedNameMonsterController : ActivityControllerBase
{
	private int ActivityId;

	private ActivityRedNameMonsterData? ActivityData;

	private bool PendingReturnToMap;

	private static ActivityRedNameMonsterController? _Instance;

	public int MyActivityId => ActivityId;

	public ActivityRedNameMonsterData? MyActivityData => ActivityData;

	public static ActivityRedNameMonsterController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		if (data != null)
		{
			ActivityController.Instance.OpenActivityById(data.Id);
		}
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		ActivityData = new ActivityRedNameMonsterData();
		ActivityData.Start();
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
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnReceivePlayerVar, (Delegate)new Action<IReadOnlyDictionary<string, VarDefinePb>>(OnReceivePlayerVar));
		EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
		EventSystem.Instance.Remove(EEventName.OnLevelPlayFirstNotify, (Delegate)new Action<int>(OnLevelPlayFirstNotify));
		EventSystem.Instance.Remove(EEventName.OnInstancePassedListInit, (Action)OnInstancePassedListInit);
		EventSystem.Instance.Remove(EEventName.OnInstanceFirstPass, (Delegate)new Action<int>(OnInstanceFirstPass));
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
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
			ActivityData.SyncClearedLevelPlays();
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	private void OnInstanceFirstPass(int instanceId)
	{
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData != null && activityData.CheckIfInOpenTime() && ActivityData.MarkBossInstanceCleared(instanceId))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	private void OnLevelPlayFirstNotify(int levelPlayId)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		ActivityRedNameMonsterData? activityData = ActivityData;
		if (activityData == null || !activityData.CheckIfInOpenTime() || !RedNameMonsterConfig.Instance.IsRedNameLevelPlay(levelPlayId))
		{
			return;
		}
		bool flag = ActivityData.MarkLevelPlayCleared(levelPlayId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		Nullable monsterConfigByPlayId = RedNameMonsterConfig.Instance.GetMonsterConfigByPlayId(levelPlayId);
		if (monsterConfigByPlayId.HasValue & flag)
		{
			IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameMonsterConfig.Instance.GetAllMonsterConfig();
			RedNameMonsterProgressTipsViewData redNameMonsterProgressTipsViewData = new RedNameMonsterProgressTipsViewData
			{
				ActivityId = ActivityId
			};
			RedNameMonster value = monsterConfigByPlayId.Value;
			redNameMonsterProgressTipsViewData.IconPath = value.IconPath;
			redNameMonsterProgressTipsViewData.FinishedCount = ActivityData.GetClearedMonsterCount();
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
		if (RedNameMonsterUtil.IsRedNameBossInstance(oldInstanceId) && !RedNameMonsterUtil.IsRedNameBossInstance(newInstanceId))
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
