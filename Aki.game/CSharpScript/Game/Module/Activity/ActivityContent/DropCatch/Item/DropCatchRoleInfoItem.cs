using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRoleInfoItem : GridProxyAbstract<float>
{
	private GenericLayout<DropCatchRoleBarItem, int>? ValueLayout;

	private const int MAX_ROLE_INFO_VALUE = 5;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ValueLayout = new GenericLayout<DropCatchRoleBarItem, int>((UUILayoutBase)(object)GetGridLayout(2), InitBarItem);
	}

	private DropCatchRoleBarItem InitBarItem()
	{
		return new DropCatchRoleBarItem();
	}

	public override void Refresh(float curValue, bool isSelected, int gridIndex)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 5; i++)
		{
			if ((float)i < curValue)
			{
				list.Add(i);
			}
		}
		string text = null;
		string text2 = null;
		switch (gridIndex)
		{
		case 0:
			text = UiResourceConfig.Instance.GetResourcePath("SP_GoldCatchIconSpeed");
			text2 = "CoinCatch_Character_Speed";
			break;
		case 1:
			text = UiResourceConfig.Instance.GetResourcePath("SP_GoldCatchIconRange");
			text2 = "CoinCatch_Character_Range";
			break;
		case 2:
			text = UiResourceConfig.Instance.GetResourcePath("SP_GoldCatchIconCharge");
			text2 = "CoinCatch_Character_Energy";
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			SetSpriteByPath(text, GetSprite(0), setSize: false);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			UUIText? text3 = GetText(1);
			if (text3 != null)
			{
				text3.ShowTextNew(text2);
			}
		}
		ValueLayout?.RefreshByData(list);
	}
}
