using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemTipsSideButton : UiPanelBase
{
	private enum EBtn
	{
		Btn,
		Sprite,
		Txt
	}

	public Action? OnClickedCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClicked)) };
	}

	public void SetSpriteByResourceId(string resourceId)
	{
		string path = UiResourceConfig.Instance?.GetResourcePath(resourceId) ?? string.Empty;
		SetSpriteByPath(path, GetSprite(1), setSize: false);
	}

	public void SetLocalTextNew(string key)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), key);
	}

	private void OnClicked()
	{
		OnClickedCb?.Invoke();
	}
}
