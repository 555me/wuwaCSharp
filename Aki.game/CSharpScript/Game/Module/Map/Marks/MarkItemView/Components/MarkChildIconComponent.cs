using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkChildIconComponent : MarkPanelBase
{
	public static class EChildComponents
	{
		public const int Icon = 0;
	}

	private string? Path;

	public string? Icon
	{
		get
		{
			return Path;
		}
		set
		{
			Path = value;
			if (GetSprite(0) != null)
			{
				UpdateIcon();
			}
		}
	}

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

	protected override void OnStart()
	{
		((UUIItem)GetSprite(0)).SetUIActive(false);
		UpdateIcon();
	}

	private void UpdateIcon()
	{
		if (string.IsNullOrEmpty(Path))
		{
			((UUIItem)GetSprite(0)).SetUIActive(false);
			return;
		}
		SetSpriteByPath(Path, GetSprite(0), setSize: false, null, (bool success) =>
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
		});
	}
}
