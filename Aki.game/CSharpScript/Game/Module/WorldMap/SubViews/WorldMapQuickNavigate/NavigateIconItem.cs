using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;

public class NavigateIconItem : GridProxyAbstract<INavigateIconItemData>
{
	public static class EChildType
	{
		public const int BtnRoot = 0;

		public const int SpriteIcon = 1;
	}

	private INavigateIconItemData? DataParam;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(INavigateIconItemData data, bool isSelected, int gridIndex)
	{
		DataParam = data;
		string path = ((data.IconId != null) ? UiResourceConfig.Instance.GetResourcePath(data.IconId) : data.IconPath);
		UUISprite sprite = GetSprite(1);
		SetSpriteByPath(path, sprite, setSize: false);
	}

	private void OnClick()
	{
		if (DataParam != null)
		{
			DataParam.ClickCallback(DataParam.Id, DataParam.MarkItem);
		}
	}
}
