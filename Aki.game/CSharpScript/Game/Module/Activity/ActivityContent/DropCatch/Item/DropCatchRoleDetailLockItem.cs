using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRoleDetailLockItem : UiPanelBase
{
	private Action ClickCallback = () =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClicked)) };
	}

	public void SetClicked(Action callback)
	{
		ClickCallback = callback;
	}

	public void OnClicked()
	{
		ClickCallback();
	}
}
