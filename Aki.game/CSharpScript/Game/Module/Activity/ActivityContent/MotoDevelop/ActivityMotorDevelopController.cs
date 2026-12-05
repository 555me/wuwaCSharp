using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;

[Controller(0)]
public class ActivityMotorDevelopController : ActivityControllerBase
{
	private const int FIRSTUNLOCK = 2;

	public int ActivityId;

	private static ActivityMotorDevelopController? _Instance;

	public static ActivityMotorDevelopController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMotoCultivate";
	}

	public override void OnActivityFirstUnlock(ActivityBaseData data)
	{
		((ActivityMotorDevelopData)data).SetActivityFirstUnlockUnReadFlag(1);
	}

	public void RefreshFirstUnlockUnReadRedDot()
	{
		ActivityMotorDevelopData activityData = GetActivityData();
		int? num = ActivityModel.Instance?.GetActivityCacheData(ActivityId, 0, 2, 0, 0);
		if (activityData.IsUnLock() && num.HasValue && num != 0)
		{
			activityData.SetActivityFirstUnlockUnReadFlag(0);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewMotorDevelop();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityMotorDevelopData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27674, (Action<IMessage, CallbackStatus>)OnMotorDevelopTaskUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27674);
	}

	public ActivityMotorDevelopData? GetActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(ActivityId) is ActivityMotorDevelopData result))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)44, "摩托开发任务活动数据更新错误，没有活动数据:", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)ActivityId)));
			return null;
		}
		return result;
	}

	protected void OnMotorDevelopTaskUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		MotorDevelopTaskUpdateNotify val = (MotorDevelopTaskUpdateNotify)msg;
		ActivityMotorDevelopData activityData = GetActivityData();
		if (activityData != null)
		{
			activityData.UpdateMotorDevelopTask((IReadOnlyList<ConditionTask>)val.Task);
			EventSystem.Instance.Emit(EEventName.OnMotorDevelopTaskUpdate);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	public void RewardReceiveRequest(List<int> taskIds)
	{
		MotorDevelopTaskRewardRequest val = MotorDevelopTaskRewardRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)16150, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MotorDevelopTaskRewardResponse val2 = (MotorDevelopTaskRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 29442);
				}
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
			}
		}), 0);
	}

	public static ActivityMotorDevelopController GetOrCreateInstance()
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
		_Instance = new ActivityMotorDevelopController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMotorDevelopController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
