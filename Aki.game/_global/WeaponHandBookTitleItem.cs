using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class WeaponHandBookTitleItem : UiPanelBase
{
	private class EWeaponHandBookTitleItemDefine
	{
		public const int TitleText = 0;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	public void Update(string titleText)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(titleText, true);
		}
	}
}
