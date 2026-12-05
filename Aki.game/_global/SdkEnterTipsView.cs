using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SdkEnterTipsView : UiTickViewBase
{
	private enum EComponents
	{
		TipsText,
		CircleImg
	}

	private bool IsCanClose;

	private SdkEnterTipsViewData? Data;

	public SdkEnterTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIItem)),
			(0, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		Data = OpenParam as SdkEnterTipsViewData;
		if (UiViewSequence != null)
		{
			UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
			{
				IsCanClose = true;
			});
		}
		RefreshText(Data);
	}

	protected override void OnBeforeShow()
	{
		SdkEnterTipsViewData? data = Data;
		if (data != null && data.NeedMask)
		{
			UiLayer.Instance.SetShowMaskLayer("SdkLoading", show: true);
		}
	}

	protected override void OnBeforeHide()
	{
		SdkEnterTipsViewData? data = Data;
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
	}

	private void RefreshText(SdkEnterTipsViewData? data)
	{
		if (data != null)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(data.Text, true);
			}
		}
	}
}
