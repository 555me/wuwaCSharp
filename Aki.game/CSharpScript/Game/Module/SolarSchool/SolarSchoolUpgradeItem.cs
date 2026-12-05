using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUpgradeItem : GridProxyAbstract<SolarSchoolAttrRankUpInfo>
{
	private class EComponent
	{
		public const int PnlSelf = 0;

		public const int TexIcon = 1;

		public const int TxtName = 2;

		public const int TxtNumOld = 3;

		public const int TxtNumNew = 4;

		public const int TexLevel = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolAttrRankUpInfo data, bool isSelected, int gridIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(data.Attr);
		if (!attrConfig.HasValue)
		{
			return;
		}
		SolarSchoolAttr value = attrConfig.Value;
		SetTextureByPath(value.YellowIconSmall, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Name);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(data.OldValue.ToString(), true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(data.NewValue.ToString(), true);
		}
		int num = SolarSchoolUtils.CalcAttrRankTier(value, data.NewValue);
		string text3 = ((num < value.RankIconLength) ? value.RankIcon(num) : null);
		if (string.IsNullOrEmpty(text3))
		{
			UUITexture? texture = GetTexture(5);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else
		{
			SetTextureShowUntilLoaded(text3, GetTexture(5));
		}
	}
}
