using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;

[Controller(0)]
public class NewbieMainController : ActivityControllerBase
{
	private static NewbieMainController? _Instance;

	public static NewbieMainController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27645, (Action<IMessage, CallbackStatus>)OnNewbieMainTaskUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27645);
	}

	private void OnNewbieMainTaskUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewbieMainTaskUpdateNotify val = (NewbieMainTaskUpdateNotify)msg;
		if (ActivityModel.Instance.GetActivityById(val.ActivityId) is NewbieMainData newbieMainData)
		{
			if (val.NewbieMainTabs != null)
			{
				newbieMainData.UpdateTabs((IList<NewbieMainTabPb>)val.NewbieMainTabs);
			}
			newbieMainData.UpdateProgressScore(val.ProgressScore);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, newbieMainData.Id);
			EventSystem.Instance.Emit(EEventName.OnNewbieMainTaskUpdate);
		}
	}

	public static void RequestFetchScoreRewardAsync(int activityId, List<int> rewardIds, Action<bool> callback)
	{
		NewbieFetchScoreRewardRequest val = NewbieFetchScoreRewardRequest.Create();
		val.ActivityId = activityId;
		val.ScoreRewardIds.AddRange((IEnumerable<int>)rewardIds);
		Net.Instance.Call((ERequestMessageId)25135, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			NewbieFetchScoreRewardResponse val2 = (NewbieFetchScoreRewardResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 29217);
				callback?.Invoke(obj: false);
			}
			else
			{
				if (ActivityModel.Instance.GetActivityById(activityId) is NewbieMainData newbieMainData)
				{
					newbieMainData.AddTakenScoreRewardIds(rewardIds);
				}
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_NewcomerMainSignin";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new NewbieMainSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new NewbieMainData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public static NewbieMainController GetOrCreateInstance()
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
		_Instance = new NewbieMainController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NewbieMainController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
