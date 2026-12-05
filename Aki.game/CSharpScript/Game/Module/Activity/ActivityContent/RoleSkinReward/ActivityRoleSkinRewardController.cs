using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;

[Controller(0)]
public class ActivityRoleSkinRewardController : ActivityControllerBase
{
	public int ActivityId;

	private static ActivityRoleSkinRewardController? _Instance;

	public static ActivityRoleSkinRewardController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15316, (Action<IMessage, CallbackStatus>)OnSkinRewardInfoUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15316);
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoverSkinMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityRoleSkinRewardSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityRoleSkinRewardData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public ActivityRoleSkinRewardData? GetSkinRewardData()
	{
		List<ActivityBaseData> currentActivitiesByType = ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)75);
		ActivityRoleSkinRewardData result = null;
		if (currentActivitiesByType != null)
		{
			result = currentActivitiesByType[0] as ActivityRoleSkinRewardData;
		}
		return result;
	}

	private void OnSkinRewardInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardInfoUpdateNotify val = (SkinRewardInfoUpdateNotify)msg;
		if (val.RewardInfo != null)
		{
			GetSkinRewardData().UpdateSkinRewardState(val.RewardInfo.ConfigId, val.RewardInfo.State);
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, ActivityId);
		}
	}

	public static ActivityRoleSkinRewardController GetOrCreateInstance()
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
		_Instance = new ActivityRoleSkinRewardController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleSkinRewardController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
