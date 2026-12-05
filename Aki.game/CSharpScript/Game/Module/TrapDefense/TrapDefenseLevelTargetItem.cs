using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelTargetItem : GridProxyAbstract<ITrapDefenseLevelTargetItemData>
{
	private class EChildType
	{
		public const int TextStarNum = 0;

		public const int TextureIcon = 1;

		public const int TextTargetDesc = 2;

		public const int ItemFinish = 3;
	}

	public ITrapDefenseLevelTargetItemData ItemData;

	public Action<ITrapDefenseLevelTargetItemData>? ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefenseLevelTargetItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.TargetStar.ToString(), true);
		}
		UUITexture texture = GetTexture(1);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(data.Info.IconKey.ToString());
		SetTextureByPath(resourcePath, texture);
		UUIText text2 = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text2, data.Info.NameKey.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(data.TargetValue));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(data.IsFinish);
		}
	}
}
