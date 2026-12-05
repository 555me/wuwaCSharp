using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShopBonusItem : GridProxyAbstract<SolarSchoolShopBonusItemData>
{
	private class EComponent
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtValue = 2;

		public const int SprScratch = 3;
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
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolShopBonusItemData data, bool isSelected, int gridIndex)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(instance.PlayerData.IsAttrImportant(data.Attr));
		}
		Nullable attrConfig = instance.GetAttrConfig(data.Attr);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			SetTextureByPath(value.YellowIconSmall, GetTexture(0));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = attrConfig.Value;
			instance2.SetLocalTextNew(text, value.Name);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SolarSchoolUtils.GetAttrDeltaText(data.Attr, data.Value), true);
			}
		}
	}
}
