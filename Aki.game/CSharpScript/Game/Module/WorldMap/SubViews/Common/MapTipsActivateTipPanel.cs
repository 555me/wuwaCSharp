using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class MapTipsActivateTipPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int SprLock = 0;

		public const int TxtActivated = 1;

		public const int BtnFunctionA = 2;
	}

	private const int HELP_ID = 119;

	private Action? FunctionButtonCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickHelpButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SetDistanceTips();
	}

	private void OnClickHelpButton()
	{
		if (FunctionButtonCallBack != null)
		{
			FunctionButtonCallBack();
		}
		else
		{
			HelpController.Instance.OpenHelpById(119);
		}
	}

	public void SetFunctionButtonCallBack(Action? callBack)
	{
		FunctionButtonCallBack = callBack;
	}

	public void SetHideTip(string? hideReason)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (hideReason != null)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(hideReason, true);
			}
		}
		else
		{
			SetActivatedTip("PlayPointClearDesc_Text");
		}
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
	}

	public void SetDistanceTips()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SetActivatedTip("QuickTravelOverDistance_Text");
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
		}
	}

	public void SetActivatedTip(string textId, bool? showBtn = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
		if (showBtn.HasValue)
		{
			UUIButtonComponent? button = GetButton(2);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(showBtn.Value);
			}
		}
	}
}
