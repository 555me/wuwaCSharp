using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class BirthdayController : UiControllerBase
{
	private static BirthdayController? _Instance;

	public static BirthdayController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.CrossDayZone, (Action)OnCrossDayZone);
		EventSystem.Instance.Add<bool>(EEventName.TsSyncBirthdayResetState, TsSyncBirthdayResetState);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.CrossDayZone, (Action)OnCrossDayZone);
		EventSystem.Instance.Remove(EEventName.TsSyncBirthdayResetState, (Delegate)new Action<bool>(TsSyncBirthdayResetState));
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24096, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			BirthDayInfoNotify notify = (BirthDayInfoNotify)msg;
			BirthdayModel.Instance.UpdateBirthdayInfo(notify);
		}));
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24096);
	}

	public static void TrySelectBirthDayCardRoleRequest(int roleId, int year)
	{
		int? selectedRoleId = BirthdayModel.Instance.GetSelectedRoleId(year);
		if (selectedRoleId.HasValue && selectedRoleId.Value != 0)
		{
			return;
		}
		BirthDayCardRoleRequest val = BirthDayCardRoleRequest.Create();
		val.RoleID = roleId;
		val.YearId = year;
		Net.Instance.Call((ERequestMessageId)28348, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BirthDayCardRoleResponse val2 = (BirthDayCardRoleResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24973);
				}
				else
				{
					BirthdayModel.Instance.SetSelectedRole(roleId, year);
				}
			}
		}), 0);
	}

	public static bool TryBirthDayRewardRequest(int year)
	{
		if (BirthdayModel.Instance.GetSelectedRoleId(year).HasValue)
		{
			return false;
		}
		BirthDayRewardRequest val = BirthDayRewardRequest.Create();
		val.YearId = year;
		Net.Instance.Call((ERequestMessageId)24549, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			BirthDayRewardResponse val2 = (BirthDayRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25552);
				}
				else
				{
					BirthdayModel.Instance.SetIsReceiveBirthdayReward(isReceiveBirthdayReward: true);
				}
			}
		}), 0);
		return true;
	}

	public void TryOpenBirthdayView(bool isInstantly = false)
	{
		if (BirthdayModel.Instance.GetBirthdayIsReset() && FunctionModel.Instance.IsOpen(10084))
		{
			SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.Birthday, ESplashScreenType.Config, () =>
			{
				int thisBirthdayYear = BirthdayModel.Instance.ThisBirthdayYear;
				UiManager.Instance.OpenView(EUiViewName.BirthdayRoleSelectView, new BirthdayInfo(BirthdayDefine.ETriggerType.Natural, thisBirthdayYear));
			});
			SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
		}
	}

	public void UseBirthdayItem(int itemId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		BirthDay value = ConfigBirthDayByItemId.GetConfig(itemId, true).Value;
		int limitYear = value.LimitYear;
		int? selectedRoleId = BirthdayModel.Instance.GetSelectedRoleId(limitYear);
		if (selectedRoleId.HasValue && selectedRoleId.Value != 0)
		{
			BirthdayRepeatEnterEvent birthdayRepeatEnterEvent = new BirthdayRepeatEnterEvent();
			birthdayRepeatEnterEvent.i_item_id = itemId;
			birthdayRepeatEnterEvent.i_trigger_type = 1;
			value = ConfigBirthDayByItemId.GetConfig(itemId, true).Value;
			birthdayRepeatEnterEvent.bird_round_id = value.Id;
			LogReportController.Instance.LogReport(birthdayRepeatEnterEvent);
			UiManager.Instance.OpenView(EUiViewName.BirthdayLetterView, new BirthdayInfo(BirthdayDefine.ETriggerType.Item, limitYear, selectedRoleId.Value));
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.BirthdayRoleSelectView, new BirthdayInfo(BirthdayDefine.ETriggerType.Item, limitYear));
		}
	}

	public void OnWorldDone()
	{
		bool flag = BirthdayModel.Instance.IsDuringBirthday();
		if (!BirthdayModel.Instance.IsReceiveBirthdayReward & flag)
		{
			TryOpenBirthdayView();
		}
	}

	public void OnCrossDayZone()
	{
		bool flag = BirthdayModel.Instance.IsDuringBirthday();
		if (!BirthdayModel.Instance.IsReceiveBirthdayReward & flag)
		{
			TryOpenBirthdayView(isInstantly: true);
		}
	}

	public void TsSyncBirthdayResetState(bool isReset)
	{
		BirthdayModel.Instance.SyncTsResetState(isReset);
	}

	public static BirthdayController GetOrCreateInstance()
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
		_Instance = new BirthdayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BirthdayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
