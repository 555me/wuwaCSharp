using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentDescription : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIText)) };
	}

	public void SetDescriptionByTextId(string textId, params string[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId, args);
	}

	public void SetDescriptionByText(string text)
	{
		GetText(1).SetText(text, true);
	}

	public void SetDescriptionVisible(bool bVisible)
	{
		((UUIItem)GetText(1)).SetUIActive(bVisible);
	}
}
