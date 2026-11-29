using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameFaceItem : UiPanelBase, IGridProxy<int>
{
	private enum EComponents
	{
		FaceSprite
	}

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int face, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		UUISprite sprite = GetSprite(0);
		bool flag = face >= 1 && face <= 6;
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		if (flag && sprite != null)
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath($"SP_IconDice{face}"), sprite, setSize: false);
		}
	}

	public void Clear()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(int data, int gridIndex)
	{
		return gridIndex;
	}
}
