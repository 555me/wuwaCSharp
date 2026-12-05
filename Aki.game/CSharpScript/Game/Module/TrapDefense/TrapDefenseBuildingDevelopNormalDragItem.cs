using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopNormalDragItem : UiPanelBase
{
	private class ENormalDrag
	{
		public const int Icon = 0;

		public const int Draggable = 1;

		public const int Cost = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void UpdateItem(TrapDefenseBuildingDevelopItemData data)
	{
		SetTextureByPath(data.GetIconPath(), GetTexture(0));
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public UUIDraggableComponent GetDraggableComp()
	{
		return GetDraggable(1);
	}
}
