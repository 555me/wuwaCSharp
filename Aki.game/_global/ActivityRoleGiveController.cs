using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ActivityRoleGiveController : ActivityControllerBase
{
	public int CurrentActivityId;

	private static ActivityRoleGiveController? _Instance;

	public static ActivityRoleGiveController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
		throw new NotImplementedException();
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityRoleXiangliyao";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewRoleGive();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		CurrentActivityId = data.Id;
		return new ActivityRoleGiveData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public void TrackMoonActivityRewardRequest()
	{
		TraceMoonPhaseRewardRequest val = TraceMoonPhaseRewardRequest.Create();
		val.ActivityId = CurrentActivityId;
		Log.Instance.Info((ELogModule)236, (ELogAuthor)35, "TrackMoonActivityRewardRequest", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)CurrentActivityId)));
		Net.Instance.Call((ERequestMessageId)27689, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			TraceMoonPhaseRewardResponse val2 = (TraceMoonPhaseRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21185);
			}
			else
			{
				ActivityRoleGiveData currentActivityData = GetCurrentActivityData();
				if (currentActivityData != null)
				{
					currentActivityData.IsGetReward = true;
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, CurrentActivityId);
					Log.Instance.Info((ELogModule)236, (ELogAuthor)35, "TrackMoonActivityRewardResponse", new ReadOnlySpan<(string, object)>(("ActivityId:", (object)CurrentActivityId)));
				}
			}
		}), 0);
	}

	public ActivityRoleGiveData? GetCurrentActivityData()
	{
		if (!(ActivityModel.Instance.GetActivityById(CurrentActivityId) is ActivityRoleGiveData result))
		{
			return null;
		}
		return result;
	}

	public static ActivityRoleGiveController GetOrCreateInstance()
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
		_Instance = new ActivityRoleGiveController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleGiveController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
