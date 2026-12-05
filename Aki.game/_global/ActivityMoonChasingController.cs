using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityMoonChasingController : ActivityControllerBase
{
	private bool IsActivityOn;

	private static ActivityMoonChasingController? _Instance;

	public static ActivityMoonChasingController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(17))
		{
			ActivityMoonChasingData obj = item as ActivityMoonChasingData;
			EUiViewName[] array = ((obj == null || obj.ActivityFlowState != EMoonChasingActivityFlow.Activity) ? new EUiViewName[4]
			{
				EUiViewName.MoonChasingMemoryView,
				EUiViewName.MoonChasingMemoryDetailView,
				EUiViewName.RewardMainView,
				EUiViewName.MoonChasingHandbookView
			} : new EUiViewName[6]
			{
				EUiViewName.MoonChasingMainView,
				EUiViewName.RewardMainView,
				EUiViewName.MoonChasingHandbookView,
				EUiViewName.BusinessMainView,
				EUiViewName.BusinessHelperView,
				EUiViewName.MoonChasingTaskView
			});
			EUiViewName[] array2 = array;
			foreach (EUiViewName viewName in array2)
			{
				if (UiManager.Instance.IsViewOpen(viewName))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMoonChasingMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewMoonChasing();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		if (!IsActivityOn)
		{
			InitMoonChasingData();
			IsActivityOn = true;
		}
		return new ActivityMoonChasingData();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		ActivityMoonChasingData obj = data as ActivityMoonChasingData;
		if (obj != null && obj.ActivityFlowState == EMoonChasingActivityFlow.Activity)
		{
			UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipMoonChasingView);
		}
	}

	public void RefreshActivityRedDot()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetCurrentActivitiesByType(17))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, item.Id);
		}
	}

	public void TrackMoonActivityTargetRewardRequest(int activityId, int id)
	{
		TrackMoonActivityRewardRequest val = TrackMoonActivityRewardRequest.Create();
		val.Id = id;
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)28834, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			TrackMoonActivityRewardResponse val2 = (TrackMoonActivityRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24303);
				}
				else if (ActivityModel.Instance.GetActivityById(activityId) is ActivityMoonChasingData activityMoonChasingData)
				{
					activityMoonChasingData.SetRewardState(id, EActivityTaskState.FinishedAndClaimed);
				}
			}
		}), 0);
	}

	public void CheckIsActivityClose()
	{
		foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(17))
		{
			if (item.CheckIfClose())
			{
				ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
				break;
			}
		}
	}

	private void InitMoonChasingData()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MoonChasingController.Instance.TrackMoonAllDataRequest();
	}

	public static ActivityMoonChasingController GetOrCreateInstance()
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
		_Instance = new ActivityMoonChasingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMoonChasingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
