using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrItem : GridProxyAbstract<ESolarSchoolSecondAttr>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TexScore = 1;

		public const int TxtName = 2;

		public const int TxtValue = 3;

		public const int SprUp = 4;

		public const int SprScratch = 5;
	}

	public Func<ESolarSchoolSecondAttr, bool>? IsAttrIncreased;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ESolarSchoolSecondAttr data, bool isSelected, int gridIndex)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(IsAttrIncreased?.Invoke(data) ?? false);
		}
		UUISprite? sprite2 = GetSprite(5);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(instance.PlayerData.IsAttrImportant(data));
		}
		Nullable attrConfig = instance.GetAttrConfig(data);
		if (!attrConfig.HasValue)
		{
			return;
		}
		SolarSchoolAttr value = attrConfig.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Name);
		SetTextureByPath(value.IconSmall, GetTexture(0));
		int attr = instance.PlayerData.GetAttr(data);
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(attr.ToString(), true);
		}
		int num = SolarSchoolUtils.CalcAttrRankTier(value, attr);
		string text2 = ((num < value.RankIconLength) ? value.RankIcon(num) : null);
		if (string.IsNullOrEmpty(text2))
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		else
		{
			SetTextureShowUntilLoaded(text2, GetTexture(1));
		}
	}
}
