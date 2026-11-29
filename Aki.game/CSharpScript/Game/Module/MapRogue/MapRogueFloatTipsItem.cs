using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueFloatTipsItem : UiPanelBase
{
	private const int TIPS_OFFSET_Y = -80;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GetItem(1).SetAnchorOffsetY(-80f);
	}

	public void SetText(string textId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textId);
	}
}
