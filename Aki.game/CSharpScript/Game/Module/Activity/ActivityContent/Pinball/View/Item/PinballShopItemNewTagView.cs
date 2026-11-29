using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballShopItemNewTagView : UiPanelBase
{
	public const string ResourceId = "UiItem_ItemBaseNew";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>();
	}
}
