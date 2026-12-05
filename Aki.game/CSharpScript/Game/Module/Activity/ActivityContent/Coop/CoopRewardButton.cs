using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopRewardButton : UiPanelBase
{
	public Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	public void SetRedDotShow(bool isShow)
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isShow);
		}
	}

	public void RefreshRewardCount(int receivedCount)
	{
		UUIText text = GetText(1);
		if (text != null)
		{
			text.SetText($"{receivedCount}", true);
		}
	}

	private void OnClickBtn()
	{
		ClickCallback?.Invoke();
	}
}
