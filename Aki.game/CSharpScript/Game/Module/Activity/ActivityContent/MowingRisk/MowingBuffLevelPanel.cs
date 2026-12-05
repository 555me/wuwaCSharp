using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffLevelPanel : UiPanelBase
{
	private class ELevelComponent
	{
		public const int LockSprite = 0;

		public const int LevelItem = 1;

		public const int LevelText = 2;

		public const int VisionLevelItem = 3;

		public const int VisionLevelText = 4;

		public const int DeprecateSprite = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshByLevelContent(string? content)
	{
		UUIItem item = GetItem(1);
		if (content == null)
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(content, true);
		}
	}
}
