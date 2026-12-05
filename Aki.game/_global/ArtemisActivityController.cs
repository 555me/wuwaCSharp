using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

[Controller(0)]
public class ArtemisActivityController : ActivityControllerBase
{
	public int CurrentDayIndex;

	private static ArtemisActivityController? _Instance;

	public static ArtemisActivityController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21651, (Action<IMessage, CallbackStatus>)OnArtemisNodeUpdateResponse);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21651);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_AimisActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ArtemisSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ArtemisActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	private void OnArtemisNodeUpdateResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ArtemisNodeUpdateNotify val = (ArtemisNodeUpdateNotify)msg;
		if (val != null)
		{
			ArtemisActivityData obj = ActivityModel.Instance?.GetActivityById(val.ActivityId) as ArtemisActivityData;
			obj?.SetUnlockIndex(val.UnlockIndex);
			obj?.SetRewardedIndex(val.RewardedIndex);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, val.ActivityId);
			EventSystem.Instance.Emit(EEventName.OnArtemisStateRefresh);
		}
	}

	public void RequestArtemisStatus(ArtemisActivityData data, int day, Action<bool>? callBack = null)
	{
		ArtemisNodeUpdateRequest val = ArtemisNodeUpdateRequest.Create();
		val.ActivityId = data.GetCacheActivityId;
		val.Index = day;
		Net.Instance.Call((ERequestMessageId)26355, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			ArtemisNodeUpdateResponse val2 = (ArtemisNodeUpdateResponse)msg;
			if (callBack != null)
			{
				callBack(val2 == null || (int)val2.Error > 0);
			}
			if (val2 != null)
			{
				if ((int)val2.Error == 0)
				{
					data?.SetRewardedIndex(day);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.GetCacheActivityId);
					EventSystem.Instance.Emit(EEventName.OnArtemisStateRefresh);
				}
				else
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 18649);
				}
			}
		}), 0);
	}

	public static ArtemisActivityController GetOrCreateInstance()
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
		_Instance = new ArtemisActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ArtemisActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
