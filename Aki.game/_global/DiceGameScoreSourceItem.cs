using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameScoreSourceItem : UiPanelBase, IGridProxy<int>
{
	private enum EComponents
	{
		SourceSprite,
		BackgroundSprite
	}

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Clear();
	}

	public void Refresh(int face, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		UUISprite sprite = GetSprite(0);
		((UUIItem)sprite).SetUIActive(true);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath($"SP_IconDice{face}"), sprite, setSize: false);
		((UUIItem)GetSprite(1)).SetUIActive(true);
	}

	public void Clear()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(int face, int gridIndex)
	{
		return gridIndex;
	}
}
