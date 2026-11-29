using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SpringManorQuestButton : UiPanelBase
{
	private static class ESpringManorQuestButton
	{
		public const int Button = 0;

		public const int RedDot = 1;
	}

	public Action? ClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickButton)) };
	}

	private void OnClickButton()
	{
		ClickCallback?.Invoke();
	}

	public void RefreshRedDot()
	{
		bool uIActive = SpringManorModel.Instance?.ActivityData.HasAnySubQuestRedDot() ?? false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}
}
