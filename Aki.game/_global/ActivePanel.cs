using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ActivePanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUIText)) };
	}

	public void SetText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textId);
	}
}
