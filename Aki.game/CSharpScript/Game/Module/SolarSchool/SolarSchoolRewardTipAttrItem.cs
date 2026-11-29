using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRewardTipAttrItem : SolarSchoolRewardTipItemBase
{
	private enum EComponent
	{
		Icon,
		Name,
		Number,
		Bg,
		State,
		SprScratch
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void InitData()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		Nullable val = ((Data == null) ? ((Nullable)null) : SolarSchoolConfig.Instance.GetAttr(Data.TargetId));
		if (val.HasValue)
		{
			SolarSchoolAttr value = val.Value;
			ESolarSchoolSecondAttr attrType = (ESolarSchoolSecondAttr)value.AttrType;
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(SolarSchoolGamePlayModel.Instance.PlayerData.IsAttrImportant(attrType));
			}
			bool flag = Data.Delta > 0;
			bool flag2 = attrType == ESolarSchoolSecondAttr.Fatigue;
			string resourceId;
			if (flag2)
			{
				resourceId = (flag ? "SP_SolarSchoolAcquireUpB" : "SP_SolarSchoolAcquireDownB");
			}
			else
			{
				resourceId = (flag ? "SP_SolarSchoolAcquireUp" : "SP_SolarSchoolAcquireDown");
			}
			string resourceId2;
			if (flag2)
			{
				resourceId2 = (flag ? "T_SolarSchoolAcquireDownBg" : "T_SolarSchoolAcquireBg");
			}
			else
			{
				resourceId2 = (flag ? "T_SolarSchoolAcquireBg" : "T_SolarSchoolAcquireDownBg");
			}
			value = val.Value;
			SetTextureByPath(value.YellowIconSmall, GetTexture(0));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = val.Value;
			instance.SetLocalTextNew(text, value.Name);
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(SolarSchoolUtils.GetAttrDeltaText(attrType, Data.Delta), true);
			}
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetSprite(4), setSize: false);
			SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId2), GetTexture(3));
		}
	}

	protected override string GetStartSequenceName()
	{
		if (!(Data != null) || Data.Delta >= 0)
		{
			return "Start01";
		}
		return "Start02";
	}
}
