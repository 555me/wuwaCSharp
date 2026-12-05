using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivitySevenDaySignController : ActivityControllerBase
{
	private static ActivitySevenDaySignController? _Instance;

	public static ActivitySevenDaySignController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)27234, (Action<IMessage, CallbackStatus>)OnSignActivitySignStateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)27234);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(data.Id);
		if (!activitySignById.HasValue)
		{
			return "";
		}
		ActivitySign value = activitySignById.Value;
		switch (value.Type)
		{
		case 1:
			value = activitySignById.Value;
			return value.PrefabResource;
		case 2:
			return "UiItem_VersionSignIn";
		case 3:
			return "UiView_NewcomerSignIn";
		default:
		{
			Log instance = Log.Instance;
			value = activitySignById.Value;
			(string, object) reference = ("Type", value.Type);
			instance.Error((ELogModule)199, (ELogAuthor)38, "签到活动类型配置错误", new ReadOnlySpan<(string, object)>(in reference));
			return "";
		}
		}
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		Nullable activitySignById = ActivitySevenDaySignConfig.Instance.GetActivitySignById(data.Id);
		if (!activitySignById.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)38, "签到活动未查到对应配置", new ReadOnlySpan<(string, object)>(("Id", (object)data.Id)));
			return new ActivitySevenDaySignView();
		}
		ActivitySign value = activitySignById.Value;
		switch (value.Type)
		{
		case 1:
			return new ActivitySevenDaySignView();
		case 2:
			return new ActivitySubViewSevenDayVersionSign();
		case 3:
			return new ActivitySubViewNewcomerSignIn();
		default:
		{
			Log instance = Log.Instance;
			value = activitySignById.Value;
			(string, object) reference = ("Type", value.Type);
			instance.Error((ELogModule)199, (ELogAuthor)38, "签到活动类型配置错误", new ReadOnlySpan<(string, object)>(in reference));
			return new ActivitySevenDaySignView();
		}
		}
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivitySevenDaySignData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnSignActivitySignStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		SignActivitySignStateNotify val = (SignActivitySignStateNotify)msg;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ActivityId", val.ActivityId);
		buffer[1] = ("SignIndex", val.Index);
		buffer[2] = ("SignState", val.SignState);
		instance.Info((ELogModule)199, (ELogAuthor)38, "[ActivitySevenDaySign][OnNotify]收到签到状态通知", (ReadOnlySpan<(string, object)>)buffer);
		(ActivityModel.Instance.GetActivityById(val.ActivityId) as ActivitySevenDaySignData)?.UpdateActivityData(val);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, val.ActivityId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
	}

	public void GetRewardByDay(int activityId, int day)
	{
		SignActivityRequest val = SignActivityRequest.Create();
		val.ActivityId = activityId;
		val.Index = day;
		Net.Instance.Call((ERequestMessageId)29384, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SignActivityResponse val2 = (SignActivityResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 18799);
			}
			else
			{
				(ActivityModel.Instance.GetActivityById(activityId) as ActivitySevenDaySignData).SetRewardToGotState(day);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	public void GetActivityFreeDrop(int activityId)
	{
		SignActivityFreeDropRequest val = SignActivityFreeDropRequest.Create();
		val.ActivityId = activityId;
		Net.Instance.Call((ERequestMessageId)27704, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? response, CallbackStatus? _) =>
		{
			(ActivityModel.Instance.GetActivityById(activityId) as ActivitySevenDaySignData).SetFreeRewardIsGet(value: true);
		}), 0);
	}

	public static ActivitySevenDaySignController GetOrCreateInstance()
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
		_Instance = new ActivitySevenDaySignController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySevenDaySignController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
