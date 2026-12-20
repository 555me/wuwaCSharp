using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayMobileButton : UiPanelBase
{
	private enum EComponentDefine
	{
		Toggle,
		Text,
		PlayPauseIcon,
		SkipIcon,
		ReplayIcon,
		FastForwardIcon
	}

	private readonly string ActionName;

	private readonly string Text;

	private readonly string? DisplayText;

	private readonly Action OnClick;

	private bool IsSelected;

	public ComboTimelineReplayMobileButton(string actionName, string text, Action onClick, string? displayText = null)
	{
		ActionName = actionName;
		Text = text;
		DisplayText = displayText;
		OnClick = onClick;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		if (DisplayText != null)
		{
			UUIText? text = GetText(1);
			text.SetRichText(true);
			text.SetText(DisplayText, true);
		}
		else
		{
			SetTextId(Text);
		}
		((UUIItem)GetSprite(2)).SetUIActive(ActionName == "演示播放和暂停");
		((UUIItem)GetSprite(3)).SetUIActive(ActionName == "演示跳过");
		((UUIItem)GetSprite(4)).SetUIActive(ActionName == "重新播放");
		((UUIItem)GetTexture(5)).SetUIActive(ActionName == "开启和停止倍速");
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		extendToggle.bLockStateOnSelect = false;
		SetSelected(selected: false);
		extendToggle.OnStateChange.Add((Action<EToggleState>)OnStateChange);
	}

	public void SetTextId(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}

	public void SetSelected(bool selected)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IsSelected = selected;
		EToggleState val = (EToggleState)(selected ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
	}

	private void OnStateChange(EToggleState _)
	{
		SetSelected(IsSelected);
		OnClick();
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((FMulticastScriptDelegate)extendToggle.OnStateChange).Clear();
		}
	}
}
