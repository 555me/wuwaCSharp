using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

public class SdkPayProductInformationView : UiViewBase
{
	private enum EComponents
	{
		ProductName,
		Content,
		BackBtn,
		ConfirmBtn
	}

	private SdkPayProductInformationViewData? ViewData;

	public SdkPayProductInformationView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickBackBtn)),
			(3, new Action(OnClickConfirmBtn))
		};
	}

	protected override void OnStart()
	{
		ViewData = OpenParam as SdkPayProductInformationViewData;
	}

	private void OnClickBackBtn()
	{
		CloseMe();
		EventSystem.Instance.Emit<ESdkDialogResult>(EEventName.SdkPayEnd, (ESdkDialogResult)0);
	}

	private void OnClickConfirmBtn()
	{
		PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
		if (platformSdk != null)
		{
			platformSdk.HidePlayStationStoreIcon();
		}
		if (ViewData != null)
		{
			ViewData.OnClickConfirmBtn(ViewData.ProductId);
		}
		CloseMe();
	}

	protected override void OnBeforeShow()
	{
		RefreshTitle();
		RefreshContent();
	}

	private void RefreshTitle()
	{
		if (ViewData != null)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(ViewData.ProductName, true);
			}
		}
	}

	private void RefreshContent()
	{
		if (ViewData != null)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(ViewData.ContentName, true);
			}
		}
	}
}
