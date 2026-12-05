using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoGradesItem : UiPanelBase
{
	private class EComponent
	{
		public const int TexScore = 0;

		public const int TxtRank = 1;

		public const int ItemScoreEmpty = 2;

		public const int ItemName = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(SolarSchoolInfoGradesData data)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(1), data.HasResult ? data.RankTextId : null, new _003C_003Ez__ReadOnlySingleElementList<object>(data.Rank));
		string path = (data.HasResult ? data.RankIconPath : null);
		TrySetTextureByPath(path, GetTexture(0));
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.HasResult);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.HasResult);
		}
	}
}
