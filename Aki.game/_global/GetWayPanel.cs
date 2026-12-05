using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class GetWayPanel : UiPanelBase
{
	private Action? ButtonFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClicked)) };
	}

	private void OnButtonClicked()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction();
		}
	}

	public void SetButtonFunction(Action func)
	{
		ButtonFunction = func;
	}

	public void SetText(string textId)
	{
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, textId);
	}
}
