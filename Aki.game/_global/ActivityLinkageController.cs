using System;
using Aki.Protocol;
using Google.Protobuf;

[Controller(0)]
public class ActivityLinkageController : ActivityControllerBase
{
	private int ActivityId;

	private static ActivityLinkageController? _Instance;

	public static ActivityLinkageController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_LinkageMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityLinkageSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new ActivityLinkageData();
	}

	public ActivityLinkageData GetActivityLinkageData()
	{
		return ActivityModel.Instance?.GetActivityById(ActivityId) as ActivityLinkageData;
	}

	public void RequestReward(int tabId)
	{
		LinkageRewardRequest val = LinkageRewardRequest.Create();
		val.ActivityId = ActivityId;
		val.ActivityPageId = tabId;
		Net.Instance.Call((ERequestMessageId)25785, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			LinkageRewardResponse val2 = (LinkageRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23303);
				}
				else
				{
					GetActivityLinkageData()?.ReceiveReward(tabId);
				}
			}
		}), 0);
	}

	public static ActivityLinkageController GetOrCreateInstance()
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
		_Instance = new ActivityLinkageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityLinkageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
