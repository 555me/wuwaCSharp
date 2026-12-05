using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

public class PlayStationNetWorkMaskView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EComponent
	{
		public const int TipsItem = 0;

		public const int TipsTxt = 1;

		public const int TipsBgSpr = 2;
	}

	private const int RETRYMAXCOUNT = 15;

	private const int CHECKGAP = 1000;

	private int? ConfirmBoxId;

	private int Number;

	private float TotalTime;

	private float DelayTime;

	private float CheckPlayStationNetWorkTime = 1000f;

	private int CurrentTryCount;

	private bool CurrentTryReConnectState = true;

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
		DelayTime = ConfigCommonParamById.GetIntConfig("network_mask_time").GetValueOrDefault();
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

	protected override void OnTick(float delta)
	{
		if (CurrentTryReConnectState)
		{
			RefreshNumberText(delta);
			TickTipsTimeVisible(delta);
			CheckPlayStationNetWork(delta);
		}
	}

	private void CheckPlayStationNetWork(float delta)
	{
		CheckPlayStationNetWorkTime += delta;
		if (!(CheckPlayStationNetWorkTime > 1000f))
		{
			return;
		}
		CheckPlayStationNetWorkTime = 0f;
		if (!CheckPlayStationNetWorkState())
		{
			CurrentTryCount++;
			if (CurrentTryCount > 15)
			{
				OnReConnectFail();
			}
		}
		else
		{
			OnReConnectSuccess();
		}
	}

	private void OnReConnectSuccess()
	{
		CloseMe();
	}

	private void OnReConnectFail()
	{
		CurrentTryReConnectState = false;
		InitBoxItem();
	}

	private void InitBoxItem()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PlayStationConnectFail);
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
		ReConnectController.Instance.Logout(ELogoutReason.PsnUnAvailable);
	}

	private void OkBtn()
	{
		CurrentTryCount = 0;
		CurrentTryReConnectState = true;
		ClearConfirmId();
	}

	private void RefreshNumberText(float delta)
	{
		TotalTime += delta;
		if (TotalTime > 1000f)
		{
			TotalTime -= 1000f;
			if (((UUIItem)GetText(1)).IsUIActiveSelf())
			{
				Number = (Number + 1) % ReconnectDefine.ellipsis.Count;
				LguiUtil.Instance.SetLocalText(GetText(1), "ReconnectingInfo", new _003C_003Ez__ReadOnlySingleElementList<object>(ReconnectDefine.ellipsis[Number]));
			}
		}
	}

	private void TickTipsTimeVisible(float deltaTime)
	{
		if (!(DelayTime < 0f))
		{
			DelayTime -= deltaTime;
			if (DelayTime < 0f)
			{
				GetItem(0).SetUIActive(true);
			}
		}
	}

	private bool CheckPlayStationNetWorkState()
	{
		if (Platform.Instance.IsPs5Platform())
		{
			return PlatformSdkManagerNew.Instance.GetPlatformSdk().IsPlatformNetworkReachable();
		}
		return false;
	}
}
