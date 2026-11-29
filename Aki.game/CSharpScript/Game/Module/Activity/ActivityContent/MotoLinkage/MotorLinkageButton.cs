using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class MotorLinkageButton : UiPanelBase
{
	private int IpId;

	private Action<int>? ClickCallback;

	private Action<int>? EnterCallback;

	private Action? ExitCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClick)) };
	}

	protected override void OnStart()
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			button.OnPointEnterCallBack.Bind((Action)OnButtonEnter);
			button.OnPointExitCallBack.Bind((Action)OnButtonExit);
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageIp ipConfig = ActivityMotorLinkageConfig.Instance.GetIpConfig(IpId);
		ActivityMotorLinkageData activityData = ActivityMotorLinkageController.Instance.ActivityData;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(activityData.IsStickerReceived(ipConfig.IpStickerList(0)));
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(activityData.IsStickerReceived(ipConfig.IpStickerList(1)));
		}
		bool uIActive = activityData.IpHasAnyRewardCanReceive(IpId);
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
	}

	public void SetIpId(int ipId)
	{
		IpId = ipId;
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	public void SetEnterCallback(Action<int> callback)
	{
		EnterCallback = callback;
	}

	public void SetExitCallback(Action callback)
	{
		ExitCallback = callback;
	}

	private void OnButtonClick()
	{
		ClickCallback?.Invoke(IpId);
	}

	private void OnButtonEnter()
	{
		EnterCallback?.Invoke(IpId);
	}

	private void OnButtonExit()
	{
		ExitCallback?.Invoke();
	}
}
