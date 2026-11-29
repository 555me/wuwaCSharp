using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PilotThrowAimItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int NormalItem = 0;

		public const int AimItem = 1;

		public const int TargetNameText = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void OnFocusTarget(string? targetPointText)
	{
		if (string.IsNullOrEmpty(targetPointText))
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		UUIItem? item3 = GetItem(0);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetUIActive(true);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(targetPointText, true);
		}
	}
}
