using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SdkTipsPopUpView : UiTickViewBase
{
	private enum EComponents
	{
		CircleImg,
		TipsText,
		PlayStationItem
	}

	private const int AUTOCLOSETIME = 10;

	private const int LOGINCLOSETIME = 2000;

	private bool IsCanClose;

	private SdkPopUpViewData? Data;

	private float CurrentRunningTime;

	public SdkTipsPopUpView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SdkPopUpViewData sdkPopUpViewData = (Data = OpenParam as SdkPopUpViewData);
		if (sdkPopUpViewData != null && sdkPopUpViewData.ViewType == ESdkPopUpViewType.Login)
		{
			if (UiViewSequence != null)
			{
				UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Expected Obj, but got Unknown
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float num) =>
					{
						IsCanClose = true;
					}), 2000f, (Stat)null, (string)null, true, 1f);
				});
			}
		}
		else if (UiViewSequence != null)
		{
			UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
			{
				if (UiViewSequence != null)
				{
					UiViewSequence.PlaySequence("Loop");
				}
			});
		}
		if (sdkPopUpViewData != null)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(sdkPopUpViewData.ViewType == ESdkPopUpViewType.Login);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(sdkPopUpViewData.ViewType == ESdkPopUpViewType.Creating);
			}
			RefreshText(sdkPopUpViewData);
		}
	}

	protected override void OnBeforeShow()
	{
		SdkPopUpViewData? data = Data;
		if (data != null && data.NeedMask)
		{
			UiLayer.Instance.SetShowMaskLayer("SdkLoading", show: true);
		}
	}

	protected override void OnBeforeHide()
	{
		SdkPopUpViewData? data = Data;
		if (data != null && data.NeedMask)
		{
			UiLayer.Instance.SetShowMaskLayer("SdkLoading", show: false);
		}
	}

	protected override void OnTick(float delta)
	{
		if (IsCanClose && IsShow)
		{
			IsCanClose = false;
			CloseMe();
		}
		if (Data?.ViewType == ESdkPopUpViewType.Creating)
		{
			CurrentRunningTime += delta / 1000f;
			if (CurrentRunningTime >= 10f)
			{
				CloseMe();
			}
		}
	}

	private void RefreshText(SdkPopUpViewData data)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(data.Text, true);
		}
	}
}
