using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class AvignonController : ActivityControllerBase
{
	private static AvignonController? _Instance;

	public static AvignonController Instance => _Instance;

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)21154, (Action<IMessage, CallbackStatus>)AvignonInfoUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)21154);
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		foreach (EUiViewName item in new List<EUiViewName>
		{
			EUiViewName.AvignonActivityMainView,
			EUiViewName.AvignonStageTaskView
		})
		{
			if (UiManager.Instance.IsViewOpen(item))
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_CollegeThemeGuide";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new AvignonActivitySubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return AvignonModel.Instance.GetAvigonoProtocolData();
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityUnlockTipAvignonView);
	}

	private void AvignonInfoUpdate(IMessage? msg, CallbackStatus? tatus)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AvignonTaskNotify notify = (AvignonTaskNotify)msg;
		AvignonModel.Instance.AvignonInfoUpdate(notify);
	}

	public void RequestTaskReward(int taskId)
	{
		AvignonRewardRequest val = AvignonRewardRequest.Create();
		val.TaskId = taskId;
		int avignonActivityId = AvignonModel.Instance.GetAvignonActivityId();
		val.ActivityId = avignonActivityId;
		Net.Instance.Call((ERequestMessageId)16650, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			AvignonRewardResponse val2 = (AvignonRewardResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26226);
				}
				else
				{
					AvignonModel.Instance.UpdateTaskRewardStatus(taskId);
				}
			}
		}), 0);
	}

	public static AvignonController GetOrCreateInstance()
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
		_Instance = new AvignonController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AvignonController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
