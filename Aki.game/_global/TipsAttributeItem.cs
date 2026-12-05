using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TipsAttributeItem : UiPanelBase
{
	private class ETipsAttributeNode
	{
		public const int SpriteBackground = 0;

		public const int TextureIcon = 1;

		public const int TxtName = 2;

		public const int TxtValue = 3;
	}

	private ITipsAttributeItemData? Data;

	public TipsAttributeItem(UUIItem uiItem, ITipsAttributeItemData data)
	{
		Data = data;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).useChangeColor = !Data.IsMainAttribute;
		SetTextureByPath(Data.IconPath, GetTexture(1));
		GetText(2).ShowTextNew(Data.Name);
		GetText(3).SetText(AttributeModel.Instance.GetFormatAttributeValueString(Data.Id, Data.Value, Data.IsRatio), true);
	}

	protected override void OnBeforeDestroy()
	{
		Data = null;
	}
}
