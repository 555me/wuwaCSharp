using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi;

public class RoleAttributeItem : UiPanelBase
{
	private enum EAttributeItemNode
	{
		AttributeText,
		ValueText,
		ArrowItem,
		PreValueText,
		AttributeIcon,
		Bg
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUITexture)),
			(5, typeof(UUIItem))
		};
	}

	public void Refresh(IAttributeInfo attrInfo)
	{
		RefreshName(attrInfo.Name);
		RefreshIcon(attrInfo.IconPath);
		GetItem(2).SetUIActive(attrInfo.ShowArrow ?? true);
		UUIText[] array = new UUIText[2]
		{
			GetText(3),
			GetText(1)
		};
		string[] array2 = new string[2] { attrInfo.PreText, attrInfo.CurText };
		for (int i = 0; i < array.Length; i++)
		{
			RefreshValueText(array[i], array2[i]);
		}
		if (attrInfo.InnerShowBg.HasValue)
		{
			RefreshBgActive(attrInfo.InnerShowBg.Value);
		}
	}

	private void RefreshIcon(string? path)
	{
		if (path != null)
		{
			SetTextureByPath(path, GetTexture(4));
		}
		((UUIItem)GetTexture(4)).SetUIActive(path != null);
	}

	private void RefreshName(string? textId)
	{
		if (textId != null)
		{
			GetText(0).ShowTextNew(textId);
		}
		((UUIItem)GetText(0)).SetUIActive(textId != null);
	}

	private void RefreshValueText(UUIText textItem, string? text)
	{
		if (text != null)
		{
			textItem.SetText(text, true);
		}
		((UUIItem)textItem).SetUIActive(text != null);
	}

	private void RefreshBgActive(bool bActive)
	{
		UUIItem item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(bActive);
		}
	}
}
