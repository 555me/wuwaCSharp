using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisGridPanel(int row = 0, int column = 0) : UiPanelBase
{
	private static class EComponents
	{
		public const int GridBg = 0;

		public const int GridIcon = 1;

		public const int Highlight = 2;
	}

	public int Row = row;

	public int Column = column;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(CellInstance data)
	{
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			string smallIconPath = data.GetSmallIconPath();
			if (!string.IsNullOrWhiteSpace(smallIconPath))
			{
				((UUIItem)sprite).SetUIActive(true);
				SetSpriteByPath(smallIconPath, sprite, setSize: false);
			}
			else
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		UUISprite sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			string bgPath = data.GetBgPath();
			if (!string.IsNullOrWhiteSpace(bgPath))
			{
				((UUIItem)sprite2).SetUIActive(true);
				SetSpriteByPath(bgPath, sprite2, setSize: false);
			}
			else
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
		}
	}
}
