using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class MonsterHandBookTitleItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void Update(string titleText)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), titleText);
	}
}
