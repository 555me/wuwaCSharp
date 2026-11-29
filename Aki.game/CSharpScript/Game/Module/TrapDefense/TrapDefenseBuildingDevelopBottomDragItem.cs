using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBottomDragItem : UiPanelBase
{
	private class EDefine
	{
		public const int Item = 0;

		public const int SpriteBg = 1;

		public const int TextureIcon = 2;

		public const int Txt = 3;
	}

	protected TrapDefenseBuildingDevelopItemData Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(TrapDefenseBuildingDevelopItemData data)
	{
		Data = data;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(data != null);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (data != null)
		{
			SetTextureByPath(data.GetIconPath(), GetTexture(2));
		}
	}

	public UUIDraggableComponent GetDraggableComp()
	{
		return GetDraggable(0);
	}

	public void OnStartDrag()
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	public void OnEndDrag()
	{
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}
}
