using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSpecialBehaviorConditionItem : GridProxyAbstract<SolarSchoolAttrRequire?>
{
	private class EComponents
	{
		public const int SprBg = 0;

		public const int TexIcon = 1;

		public const int SprAchieve = 2;

		public const int SprNotAchieve = 3;

		public const int TxtName = 4;

		public const int TxtNum = 5;

		public const int PnlContent = 6;

		public const int PnlNone = 7;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolAttrRequire? data, bool isSelected, int gridIndex)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(data.HasValue);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(!data.HasValue);
		}
		if (!data.HasValue)
		{
			return;
		}
		SolarSchoolAttrRequire value = data.Value;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable attrConfig = instance.GetAttrConfig(value.Attr);
		if (attrConfig.HasValue)
		{
			int attr = instance.PlayerData.GetAttr(value.Attr);
			bool flag = attr >= value.RequireValue;
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(4);
			SolarSchoolAttr value2 = attrConfig.Value;
			instance2.SetLocalTextNew(text, value2.Name);
			string path;
			if (!flag)
			{
				value2 = attrConfig.Value;
				path = value2.IconNotReach;
			}
			else
			{
				value2 = attrConfig.Value;
				path = value2.IconReach;
			}
			SetTextureByPath(path, GetTexture(1));
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(string.Format(ConfigMultiTextLang.GetLocalTextNew(flag ? "SolarSchool_Tepi_3" : "SolarSchool_Tepi_2", (string)null) ?? string.Empty, attr, value.RequireValue), true);
			}
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(flag);
			}
			UUISprite? sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(!flag);
			}
			UUISprite sprite3 = GetSprite(0);
			if (sprite3 != null)
			{
				bool flag2 = flag;
				Nullable val = ((UUIItem)sprite3).changeColor;
				((UUIItem)sprite3).SetChangeColor(flag2, ref val);
			}
		}
	}
}
