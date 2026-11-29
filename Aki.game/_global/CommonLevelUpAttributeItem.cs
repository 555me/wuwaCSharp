using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class CommonLevelUpAttributeItem : GridProxyAbstract<IAttributeInfo>
{
	private enum EComponent
	{
		AttributeText,
		BeforeText,
		ArrowItem,
		AfterText,
		AttributeTexture
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture))
		};
	}

	public override void Refresh(IAttributeInfo data, bool isSelected, int gridIndex)
	{
		if (data.IconPath != null)
		{
			SetTextureByPath(data.IconPath, GetTexture(4));
		}
		((UUIItem)GetTexture(4)).SetUIActive(data.IconPath != null);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		if (!string.IsNullOrEmpty(data.PreText))
		{
			GetText(1).SetText(data.PreText, true);
		}
		else
		{
			((UUIItem)GetText(1)).SetUIActive(false);
		}
		GetItem(2).SetUIActive(data.ShowArrow == true);
		if (!string.IsNullOrEmpty(data.CurText))
		{
			GetText(3).SetText(data.CurText, true);
		}
		else
		{
			((UUIItem)GetText(3)).SetUIActive(false);
		}
	}
}
