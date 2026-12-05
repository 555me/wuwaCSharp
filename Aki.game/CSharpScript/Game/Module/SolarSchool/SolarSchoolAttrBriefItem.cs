using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAttrBriefItem : GridProxyAbstract<ESolarSchoolSecondAttr>
{
	private class EComponents
	{
		public const int TxtValue = 0;

		public const int SprLineR = 1;

		public const int TextureIcon = 2;

		public const int SprUp = 3;

		public const int SprScratch = 4;
	}

	public Func<ESolarSchoolSecondAttr, bool>? IsAttrIncreased;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ESolarSchoolSecondAttr data, bool isSelected, int gridIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(IsAttrIncreased?.Invoke(data) ?? false);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(instance.PlayerData.IsAttrImportant(data));
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(instance.PlayerData.GetAttr(data).ToString(), true);
		}
		UUISprite? sprite3 = GetSprite(1);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(data == ESolarSchoolSecondAttr.Popularity);
		}
		Nullable attrConfig = instance.GetAttrConfig(data);
		object obj;
		if (!attrConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolAttr valueOrDefault = attrConfig.GetValueOrDefault();
			obj = valueOrDefault.IconSmall;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text2 = (string)obj;
		if (!string.IsNullOrEmpty(text2))
		{
			SetTextureByPath(text2, GetTexture(2));
		}
	}
}
