using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FurnitureGetWayButtonItem : UiPanelBase
{
	private IFurnitureGetWayButtonItemData? Data;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickJumpButton)) };
	}

	public void Refresh(IFurnitureGetWayButtonItemData data)
	{
		Data = data;
		if (Data.NameTextId != null)
		{
			if (Data.NameTextParams != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.NameTextId, Data.NameTextParams);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), Data.NameTextId);
			}
		}
	}

	private void OnClickJumpButton()
	{
		Data?.JumpFunction?.Invoke();
	}
}
