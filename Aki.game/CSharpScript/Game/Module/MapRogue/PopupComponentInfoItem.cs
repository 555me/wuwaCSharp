using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class PopupComponentInfoItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText))
		};
	}

	public void Refresh(string titleId, int itemId, string valueTxt)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), titleId);
		SetItemIcon(GetTexture(1), itemId);
		GetText(2).SetText(valueTxt, true);
	}
}
