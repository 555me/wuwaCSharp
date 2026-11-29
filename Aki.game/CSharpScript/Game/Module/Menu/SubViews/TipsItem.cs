using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class TipsItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
	}

	protected override void OnBeforeShow()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
		SetButtonUiActive(2, value: false);
	}
}
