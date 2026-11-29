using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

[Controller(0)]
public class MoonSignInController : ActivityControllerBase
{
	private int ActivityId;

	private static MoonSignInController? _Instance;

	public static MoonSignInController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivityMoonPhase";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new MoonSignInSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityId = data.Id;
		return new MoonSignInData();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemNotify, OnAddSpecialItem);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemNotify, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddSpecialItem));
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	public MoonSignInData? GetData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId) as MoonSignInData;
	}

	public void MoonPhaseRandomRequest(int activityId)
	{
		MoonPhaseRandomRequest val = MoonPhaseRandomRequest.Create();
		Net.Instance.Call((ERequestMessageId)20962, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MoonPhaseRandomResponse val2 = (MoonPhaseRandomResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16645);
				}
				else
				{
					MoonSignInData data = GetData();
					if (val2.Result != null && data != null)
					{
						data.HaveSelectMoonPhaseSelectList.Add(val2.Result);
						data.SelectMoonPhaseList.Add(val2.Result.MoonPhaseId);
						data.CurrentMoonId = val2.Result.MoonPhaseId;
					}
					MoonSignInDetailViewOpenData param = new MoonSignInDetailViewOpenData
					{
						MoonId = val2.Result.MoonPhaseId,
						Wishing = true
					};
					UiManager.Instance.OpenView(EUiViewName.MoonSignInDetailView, param);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
				}
			}
		}), 0);
	}

	public void MoonPhaseRewardRequest(int activityId)
	{
		MoonPhaseRewardRequest val = MoonPhaseRewardRequest.Create();
		Net.Instance.Call((ERequestMessageId)29572, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			MoonPhaseRewardResponse val2 = (MoonPhaseRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19983);
				}
				MoonSignInData data = GetData();
				if (data != null)
				{
					data.MoonGrandReward = true;
				}
				EventSystem.Instance.Emit(EEventName.MoonSignRewardRefresh);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
			}
		}), 0);
	}

	private void OnAddSpecialItem(IReadOnlyList<IProto_NormalItem> itemList)
	{
		MoonSignInData data = GetData();
		if (data == null)
		{
			return;
		}
		foreach (IProto_NormalItem item in itemList)
		{
			if (item.Id == data.UseItemId)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, data.Id);
			}
		}
	}

	public static MoonSignInController GetOrCreateInstance()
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
		_Instance = new MoonSignInController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonSignInController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
