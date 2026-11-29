using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingQuestShapePanelItem : GridProxyAbstract<(int, int)>
{
	private class EComponentDefine
	{
		public const int Sprite = 0;
	}

	public int RowIndex;

	public int ColumnIndex;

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

	public override void Refresh((int, int) data, bool isSelected, int gridIndex)
	{
		(RowIndex, ColumnIndex) = data;
	}

	public void SetGirdSprite(int category, string path)
	{
		if (category == 0)
		{
			UUISprite sprite = GetSprite(0);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_GridEmpty");
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		else
		{
			UUISprite sprite2 = GetSprite(0);
			SetSpriteByPath(path, sprite2, setSize: false);
		}
	}
}
