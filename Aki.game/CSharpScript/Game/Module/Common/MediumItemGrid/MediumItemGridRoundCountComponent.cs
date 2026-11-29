using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.MediumItemGrid;

public class MediumItemGridRoundCountComponent : MediumItemGridComponent
{
	private enum EComponents
	{
		SpriteBg,
		TxtRound
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemGridRound";
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnRefresh(object? data)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!(data is int num))
		{
			SetActive(visibility: false);
			return;
		}
		UUISprite sprite = GetSprite(0);
		bool flag = num == 0;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag, ref val);
		SetRound(num);
		SetActive(visibility: true);
	}

	public void SetRound(int round)
	{
		GetText(1).SetText(round.ToString(), true);
	}
}
