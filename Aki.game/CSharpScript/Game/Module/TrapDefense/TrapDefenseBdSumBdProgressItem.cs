using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdSumBdProgressItem : GridProxyAbstract<ITrapDefenseBdProgressInfo>
{
	private class EChildType
	{
		public const int SpriteArrow = 0;

		public const int ItemProgressRoot = 1;

		public const int SpriteProgress = 2;
	}

	public ITrapDefenseBdProgressInfo ItemData;

	public Action<ITrapDefenseBdProgressInfo> ClickCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefenseBdProgressInfo data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		bool isShowQualityArrow = data.IsShowQualityArrow;
		UUISprite sprite = GetSprite(0);
		((UUIItem)sprite).SetUIActive(false);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(data.IsActive);
		}
		if (isShowQualityArrow)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(data.QualityArrowRes.ToString());
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		ETrapDefenseBdBuffQuality curActiveQualityPool = data.BdData.GetCurActiveQualityPool();
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath($"SP_BdProgress_{(int)curActiveQualityPool}");
		SetSpriteByPath(resourcePath2, GetSprite(2), setSize: false);
	}

	public void SetQualityArrowShow(bool show)
	{
		if (ItemData.IsShowQualityArrow)
		{
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(show);
			}
		}
	}
}
