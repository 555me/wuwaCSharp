using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageGetScoreBtnItem : UiPanelBase
{
	private class ENode
	{
		public const int Btn = 0;

		public const int ItemRedDot = 1;
	}

	public Action? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickReward)) };
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void OnClickReward()
	{
		OnClickCallback?.Invoke();
	}
}
