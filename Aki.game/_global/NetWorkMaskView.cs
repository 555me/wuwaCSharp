using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NetWorkMaskView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private int Number;

	private float TotalTime;

	private int? ConfirmBoxId = 0;

	private float DelayTime;

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)ReConnectSuccess);
		EventSystem.Instance.Add(EEventName.ReConnectFail, (Action)ReConnectFail);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)ReConnectSuccess);
		EventSystem.Instance.Remove(EEventName.ReConnectFail, (Action)ReConnectFail);
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TotalTime = 0f;
		Number = 0;
		bool flag = ReConnectModel.Instance.IsRpcEmpty();
		int? intConfig = ConfigCommonParamById.GetIntConfig("network_mask_time");
		DelayTime = (flag ? 100 : (intConfig ?? 100));
		GetItem(0).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		ClearConfirmId();
	}

	private void ClearConfirmId()
	{
		if (ConfirmBoxId.HasValue)
		{
			ConfirmBoxController.Instance.CloseNetWorkConfirmBoxView(ConfirmBoxId.Value);
			ConfirmBoxId = null;
		}
	}

	private void TickTipsTimeVisible(float deltaTime)
	{
		if (!(DelayTime < 0f) && !Net.Instance.IsNotifyCallbackPaused())
		{
			DelayTime -= deltaTime;
			if (DelayTime < 0f)
			{
				GetItem(0).SetUIActive(true);
				_ = ReConnectModel.Instance.GetUnResponsedRpcStr().Length;
				_ = 0;
			}
		}
	}

	protected override void OnTick(float delta)
	{
		TotalTime += delta;
		if (TotalTime > 1000f)
		{
			TotalTime -= 1000f;
			if (((UUIItem)GetText(1)).IsUIActiveSelf())
			{
				Number++;
				if (Number >= ReconnectDefine.ellipsis.Count)
				{
					Number = 0;
				}
				LguiUtil.Instance.SetLocalText(GetText(1), "ReconnectingInfo", new _003C_003Ez__ReadOnlySingleElementList<object>(ReconnectDefine.ellipsis[Number]));
			}
		}
		TickTipsTimeVisible(delta);
	}

	private void InitBoxItem()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.NetWorkMaskTip);
		confirmBoxDataNew.FunctionMap[0] = OkBtn;
		confirmBoxDataNew.FunctionMap[1] = BackBtn;
		confirmBoxDataNew.FunctionMap[2] = OkBtn;
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew, (bool success, int viewId) =>
		{
			ConfirmBoxId = viewId;
		});
	}

	private void BackBtn()
	{
		ReConnectController.Instance.Logout(ELogoutReason.NetWorkMaskViewBackBtn);
	}

	private void OkBtn()
	{
	}

	private void ReConnectSuccess()
	{
		UiManager.Instance.CloseView(EUiViewName.NetWorkMaskView);
	}

	private void ReConnectFail()
	{
		InitBoxItem();
	}
}
