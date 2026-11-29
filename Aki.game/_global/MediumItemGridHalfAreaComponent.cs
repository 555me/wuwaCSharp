using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class MediumItemGridHalfAreaComponent : MediumItemGridComponent
{
	private class EChildType
	{
		public const int Sprite = 0;
	}

	protected override string GetResourceId()
	{
		return "UiItem_ItemTagTeam";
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

	protected override void OnRefresh(object? data)
	{
		if (data is HaveAreaInfo haveAreaInfo)
		{
			string halfAreaResId = GetHalfAreaResId(haveAreaInfo.BelongTo);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(halfAreaResId);
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
			SetActive(visibility: true);
		}
	}

	private string GetHalfAreaResId(ETeamBelong belongTo = ETeamBelong.FirstPart)
	{
		if (belongTo != ETeamBelong.FirstPart)
		{
			return "SP_ComTagTeam2";
		}
		return "SP_ComTagTeam1";
	}
}
