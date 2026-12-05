using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class ToolWindowButtonItem : ButtonAndTextItem
{
	public ToolWindowButtonItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		ComponentRegisterInfos.Add((2, typeof(UUISprite)));
	}

	protected override void OnStart()
	{
		SetIconVisible(bVisible: false);
	}

	public void RefreshIcon(string iconPath, Action<bool>? callback = null)
	{
		SetSpriteByPath(iconPath, GetSprite(2), setSize: false, null, callback);
	}

	public void SetIconVisible(bool bVisible)
	{
		((UUIItem)GetSprite(2)).SetUIActive(bVisible);
	}
}
