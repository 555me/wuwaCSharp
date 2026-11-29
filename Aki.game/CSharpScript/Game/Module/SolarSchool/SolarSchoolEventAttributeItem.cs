using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEventAttributeItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtValue = 2;

		public const int TexScore = 3;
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
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshAttr(ESolarSchoolSecondAttr attrId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int attr = instance.PlayerData.GetAttr(attrId);
		Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(instance.ActivityId, (int)attrId);
		if (!val.HasValue)
		{
			return;
		}
		SolarSchoolAttr value = val.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
		SetTextureByPath(value.YellowIconSmall, GetTexture(0));
		GetText(2).SetText(attr.ToString(), true);
		int num = SolarSchoolUtils.CalcAttrRankTier(value, attr);
		string text = ((num < value.RankIconLength) ? value.RankIcon(num) : null);
		if (string.IsNullOrEmpty(text))
		{
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else
		{
			SetTextureShowUntilLoaded(text, GetTexture(3));
		}
	}
}
