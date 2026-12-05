using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureAreaFinishTipItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(string content)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), content);
	}
}
