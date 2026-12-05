using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBehaviorDonePopupItem : GridProxyAbstract<SolarSchoolBehaviorDoneAttrData>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtOldValue = 2;

		public const int TxtNewValue = 3;

		public const int TxtGainValue = 4;

		public const int TexBg = 5;

		public const int SprScratch = 6;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolBehaviorDoneAttrData data, bool isSelected, int gridIndex)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(instance.PlayerData.IsAttrImportant(data.Attr));
		}
		Nullable attrConfig = instance.GetAttrConfig(data.Attr);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			SetTextureByPath(value.IconSmall, GetTexture(0));
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = attrConfig.Value;
			instance2.SetLocalTextNew(text, value.Name);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SolarSchoolUtils.GetAttrValueText(data.Attr, data.OldValue), true);
			}
			UUIText? text3 = GetText(3);
			if (text3 != null)
			{
				text3.SetText(SolarSchoolUtils.GetAttrValueText(data.Attr, data.NewValue), true);
			}
			int delta = data.NewValue - data.OldValue;
			UUIText? text4 = GetText(4);
			if (text4 != null)
			{
				text4.SetText(SolarSchoolUtils.GetAttrDeltaText(data.Attr, delta), true);
			}
			UUITexture? texture = GetTexture(5);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(gridIndex % 2 == 0);
			}
		}
	}
}
