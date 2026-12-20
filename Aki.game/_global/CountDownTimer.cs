using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GeneralLogicTree.View.CountDown;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CountDownTimer : LogicTreeTimerBase
{
	private const int GENERAL_TIP_ID = 19;

	private const int ONE_HUNDRED = 100;

	private double TimerEndTime;

	private double TimerPauseTime;

	private double TimerStartTime;

	private double TimerRunningDelta;

	private bool RequestedEnd;

	private double LastTickTime;

	private readonly ETimerUiType UiType;

	private readonly int NodeId;

	private readonly string? UiTitle;

	private bool EventsRegistered;

	public CountDownTimer(long treeIncId, int nodeId, ETimerType timerType, ETimerUiType uiType, string uiTitle, double intervalTime)
		: base(treeIncId, ETimerTypeExtensions.ToEnumString(timerType), needTick: true, intervalTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		NodeId = nodeId;
		UiType = uiType;
		UiTitle = uiTitle;
	}

	public override void Destroy()
	{
		EndShowTimer();
		EventsRegistered = false;
		base.Destroy();
	}

	protected void OnAddEvents()
	{
		if (!EventsRegistered)
		{
			EventSystem.Instance.Add<long, ETimerType, TimerSetType, int>(EEventName.GeneralLogicTreeTimerInfoChanged, OnTimerInfoChanged);
			EventSystem.Instance.Add(EEventName.FailRangeTimerStartShow, (Action)OnFailRangeTimerStartShow);
			EventSystem.Instance.Add(EEventName.FailRangeTimerEndShow, (Action)OnFailRangeTimerEndShow);
			EventsRegistered = true;
		}
	}

	protected void OnRemoveEvents()
	{
		if (EventsRegistered)
		{
			EventSystem.Instance.Remove(EEventName.GeneralLogicTreeTimerInfoChanged, (Delegate)new Action<long, ETimerType, TimerSetType, int>(OnTimerInfoChanged));
			EventSystem.Instance.Remove(EEventName.FailRangeTimerStartShow, (Action)OnFailRangeTimerStartShow);
			EventSystem.Instance.Remove(EEventName.FailRangeTimerEndShow, (Action)OnFailRangeTimerEndShow);
			EventsRegistered = false;
		}
	}

	private void OnTimerInfoChanged(long treeIncId, ETimerType timerType, TimerSetType setType, int seconds)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		if (treeIncId != 0L && treeIncId == TreeId && !(InnerTimerType != ETimerTypeExtensions.ToEnumString(timerType)))
		{
			int num = seconds * 1000;
			switch ((int)setType)
			{
			case 0:
				TimerEndTime += num;
				break;
			case 1:
				TimerEndTime -= num;
				break;
			case 2:
				TimerEndTime = TimeUtil.Instance.GetServerTimeStamp() + (double)num;
				break;
			}
			NotifyTimerUiChange(GetRemainTime());
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		double serverStopTimeStamp = TimeUtil.Instance.GetServerStopTimeStamp();
		double num = serverStopTimeStamp - LastTickTime;
		LastTickTime = serverStopTimeStamp;
		TimerRunningDelta += num;
		double remainTime = GetRemainTime();
		if (remainTime < 0.0)
		{
			RequestTimerEnd();
		}
		else if ((int)UiType != 2)
		{
			NotifyTimerUiChange(remainTime);
		}
	}

	private void RequestTimerEnd()
	{
		if (!RequestedEnd)
		{
			RequestedEnd = true;
			EndShowTimer();
			GeneralLogicTreeController.Instance.RequestTimerEnd(TreeId, TimerType);
		}
	}

	public override void StartShowTimer(double endTime, double pauseTime)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if (endTime != 0.0)
		{
			TimerEndTime = endTime;
			TimerPauseTime = pauseTime;
			TimerStartTime = TimeUtil.Instance.GetServerStopTimeStamp();
			TimerRunningDelta = 0.0;
			LastTickTime = TimerStartTime;
			GeneralLogicTreeModel.Instance.SetTimerUiOwnerId(TreeId);
			if ((int)UiType != 2)
			{
				TryOpenCountDownUi();
			}
			OnAddEvents();
		}
	}

	public override void EndShowTimer()
	{
		OnRemoveEvents();
		TryCloseCountDownUi();
	}

	private void TryOpenCountDownUi()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ETimerUiType, int> countDownTimerViewMap = GeneralLogicTreeModel.Instance.CountDownTimerViewMap;
		int? num = ((countDownTimerViewMap != null) ? DictionaryExtension.GetValueOrNull<ETimerUiType, int>((IReadOnlyDictionary<ETimerUiType, int>)countDownTimerViewMap, UiType) : ((int?)null));
		if (!num.HasValue)
		{
			OpenCountDownUi();
			return;
		}
		if (num.Value == NodeId)
		{
			NotifyTimerUiChange(GetRemainTime());
			return;
		}
		Dictionary<ETimerUiType, List<(int, Action)>> countDownTimerFuncMap = GeneralLogicTreeModel.Instance.CountDownTimerFuncMap;
		if (countDownTimerFuncMap != null)
		{
			if (!countDownTimerFuncMap.TryGetValue(UiType, out var value))
			{
				value = (countDownTimerFuncMap[UiType] = new List<(int, Action)>());
			}
			value.Add((NodeId, TryOpenCountDownUi));
		}
	}

	private void TryCloseCountDownUi()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		int? num = GeneralLogicTreeModel.Instance.CountDownTimerViewMap?.GetValueOrDefault(UiType);
		if (!num.HasValue)
		{
			return;
		}
		if (num == NodeId)
		{
			NotifyTimerUiChange(0.0);
			return;
		}
		Dictionary<ETimerUiType, List<(int, Action)>> countDownTimerFuncMap = GeneralLogicTreeModel.Instance.CountDownTimerFuncMap;
		List<(int, Action)> list = ((countDownTimerFuncMap != null) ? countDownTimerFuncMap.GetValueOrDefault(UiType) : null);
		if (list != null && list.Count != 0)
		{
			int num2 = ListExtensions.IndexOf<(int, Action)>((IReadOnlyList<(int, Action)>)list, (Func<(int, Action), bool>)(((int, Action) x) => x.Item1 == NodeId));
			if (num2 > 0)
			{
				list.RemoveAt(num2);
			}
			if (list.Count == 0)
			{
				GeneralLogicTreeModel.Instance.CountDownTimerFuncMap?.Remove(UiType);
			}
		}
	}

	private void OpenNextCountDownUi()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		GeneralLogicTreeModel.Instance.CountDownTimerViewMap?.Remove(UiType);
		Dictionary<ETimerUiType, List<(int, Action)>> countDownTimerFuncMap = GeneralLogicTreeModel.Instance.CountDownTimerFuncMap;
		List<(int, Action)> list = ((countDownTimerFuncMap != null) ? countDownTimerFuncMap.GetValueOrDefault(UiType) : null);
		if (list != null && list.Count != 0)
		{
			(int, Action) tuple = default;
			if (ListExtensions.TryPop<(int, Action)>((IList<(int, Action)>)list, ref tuple))
			{
				tuple.Item2();
			}
			if (list.Count == 0)
			{
				GeneralLogicTreeModel.Instance.CountDownTimerFuncMap?.Remove(UiType);
			}
		}
	}

	private void OpenCountDownUi()
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected I4, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		double remainTime = GetRemainTime();
		if (remainTime <= 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("开始时间", TimerStartTime);
			buffer[1] = ("结束时间", TimerEndTime);
			buffer[2] = ("treeIncId", TreeId);
			instance.Info((ELogModule)128, (ELogAuthor)19, "倒计时剩余时间不足", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Dictionary<ETimerUiType, int> countDownTimerViewMap = GeneralLogicTreeModel.Instance.CountDownTimerViewMap;
		if (countDownTimerViewMap != null)
		{
			countDownTimerViewMap[UiType] = NodeId;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("开始时间", TimerStartTime);
		buffer2[1] = ("结束时间", TimerEndTime);
		buffer2[2] = ("treeIncId", TreeId);
		instance2.Info((ELogModule)128, (ELogAuthor)19, "倒计时开始", (ReadOnlySpan<(string, object)>)buffer2);
		ETimerUiType uiType = UiType;
		switch ((int)uiType)
		{
		case 0:
			OpenDefaultPromptCountDown(remainTime);
			break;
		case 1:
			OpenChallengeCountDown(remainTime);
			break;
		case 3:
			OpenShipTowerCountDown(remainTime);
			break;
		case 4:
			OpenGreatSwordCountDown(remainTime);
			break;
		case 5:
			OpenMotorcycleCountDown(remainTime);
			break;
		case 6:
			OpenCyberpunkCountDown(remainTime);
			break;
		case 2:
			break;
		}
	}

	private void OpenDefaultPromptCountDown(double remainTime)
	{
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptInfo = GenericPromptConfig.Instance.GetPromptInfo(19);
		string[] array = new string[3];
		double num = Math.Floor(remainTime % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute);
		double num2 = Math.Floor(remainTime % TimeUtil.Instance.Minute);
		double num3 = Math.Floor((remainTime - Math.Floor(remainTime)) * 100.0);
		array[0] = $"{((num < 10.0) ? "0" : "")}{num}";
		array[1] = $"{((num2 < 10.0) ? "0" : "")}{num2}";
		array[2] = $"{((num3 < 10.0) ? "0" : "")}{num3}";
		if (UiManager.Instance.GetViewByName(EUiViewName.CountDownFloatTips) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			GenericPromptController instance = GenericPromptController.Instance;
			GenericPrompt value = promptInfo.Value;
			instance.ShowPromptByItsType<object>((EPromptSubViewType)value.TypeId, null, null, null, array, 19);
		}
		NotifyTimerUiChange(remainTime);
	}

	private void OpenChallengeCountDown(double remainTime)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.CountDownChallenge) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			ChallengeCountDownViewParams param = new ChallengeCountDownViewParams(TimerEndTime, UiTitle);
			UiManager.Instance.OpenView(EUiViewName.CountDownChallenge, param);
		}
		NotifyTimerUiChange(remainTime);
	}

	private void OpenShipTowerCountDown(double remainTime)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.ShipTowerCountDownView) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			UiManager.Instance.OpenView(EUiViewName.ShipTowerCountDownView, new ShipTowerCountDownView.Params
			{
				EndTime = TimerEndTime
			});
		}
		NotifyTimerUiChange(remainTime);
	}

	private void OpenGreatSwordCountDown(double remainTime)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.GreatSwordCountDownView) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			ChallengeCountDownViewParams param = new ChallengeCountDownViewParams(TimerEndTime, UiTitle);
			UiManager.Instance.OpenView(EUiViewName.GreatSwordCountDownView, param);
		}
		NotifyTimerUiChange(remainTime);
	}

	private void OpenMotorcycleCountDown(double remainTime)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.MotorcycleCountDownView) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			UiManager.Instance.OpenView(EUiViewName.MotorcycleCountDownView);
		}
		NotifyTimerUiChange(remainTime);
	}

	private void OpenCyberpunkCountDown(double remainTime)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.CyberpunkCountDownView) == null || GeneralLogicTreeModel.Instance.CountDownViewClosing)
		{
			SimpleLogicTreeCountDownViewParam param = new SimpleLogicTreeCountDownViewParam
			{
				Title = UiTitle
			};
			UiManager.Instance.OpenView(EUiViewName.CyberpunkCountDownView, param);
		}
		NotifyTimerUiChange(remainTime);
	}

	public override double GetRemainTime()
	{
		double val = (TimerEndTime - (TimerStartTime + TimerRunningDelta)) / 1000.0;
		return Math.Max(val2: (TimerPauseTime != 0.0) ? ((TimerEndTime - TimerPauseTime) / 1000.0) : (-1.0), val1: Math.Max(val, 0.0));
	}

	private void NotifyTimerUiChange(double remainTime)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		if (!GeneralLogicTreeModel.Instance.IsTimerUiOwner(TreeId))
		{
			return;
		}
		EUiViewName eUiViewName = EUiViewName.CountDownFloatTips;
		ETimerUiType uiType = UiType;
		switch ((int)uiType)
		{
		case 0:
			eUiViewName = EUiViewName.CountDownFloatTips;
			break;
		case 1:
			eUiViewName = EUiViewName.CountDownChallenge;
			break;
		case 3:
			eUiViewName = EUiViewName.ShipTowerCountDownView;
			break;
		case 4:
			eUiViewName = EUiViewName.GreatSwordCountDownView;
			break;
		case 5:
			eUiViewName = EUiViewName.MotorcycleCountDownView;
			break;
		case 6:
			eUiViewName = EUiViewName.CyberpunkCountDownView;
			break;
		}
		UiViewBase viewByName = UiManager.Instance.GetViewByName(eUiViewName);
		if (viewByName == null)
		{
			OpenNextCountDownUi();
		}
		else if (remainTime == 0.0)
		{
			if (viewByName.ClosePromise != null)
			{
				OpenNextCountDownUi();
				return;
			}
			GeneralLogicTreeModel.Instance.CountDownViewClosing = true;
			UiManager.Instance.CloseView(eUiViewName, (bool success) =>
			{
				if (success)
				{
					GeneralLogicTreeModel.Instance.CountDownViewClosing = false;
					OpenNextCountDownUi();
				}
			});
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnGamePlayCdChanged, remainTime, TimerEndTime);
		}
	}

	private void OnFailRangeTimerStartShow()
	{
		TryCloseCountDownUi();
	}

	private void OnFailRangeTimerEndShow()
	{
		TryOpenCountDownUi();
	}
}
