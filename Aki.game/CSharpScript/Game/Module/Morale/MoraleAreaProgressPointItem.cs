using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaProgressPointItem : GridProxyAbstract<MoraleAreaProgressData>
{
	private enum EChildType
	{
		ItemPoint
	}

	public MoraleAreaProgressData ItemData;

	public Action<MoraleAreaProgressData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(MoraleAreaProgressData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		SetUiProgressByScore(data.StartScore);
	}

	private void SetPointShow(bool show)
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(show);
		}
	}

	public void SetUiProgressByScore(int score)
	{
		bool pointShow = score >= ItemData.TargetScore;
		SetPointShow(pointShow);
	}
}
