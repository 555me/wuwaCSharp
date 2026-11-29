using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AbyssDangoCircleQualityItem : UiPanelBase
{
	private class EComponent
	{
		public const int MiddleSprite = 0;

		public const int TopSprite = 1;

		public const int LeftTopSprite = 2;

		public const int LeftSprite = 3;

		public const int LeftBottomSprite = 4;

		public const int BottomSprite = 5;

		public const int RightBottomSprite = 6;

		public const int RightSprite = 7;

		public const int RightTopSprite = 8;
	}

	private readonly Dictionary<int, UUISprite> QualitySpriteMap = new Dictionary<int, UUISprite>();

	private readonly List<UUISprite> SpriteList = new List<UUISprite>();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SpriteList.Add(GetSprite(0));
		QualitySpriteMap[0] = GetSprite(0);
		SpriteList.Add(GetSprite(2));
		QualitySpriteMap[1] = GetSprite(2);
		SpriteList.Add(GetSprite(1));
		QualitySpriteMap[2] = GetSprite(1);
		for (int i = 0; i < 6; i++)
		{
			UUISprite sprite = GetSprite(8 - i);
			SpriteList.Add(sprite);
			QualitySpriteMap[i + 3] = sprite;
		}
		foreach (UUISprite sprite2 in SpriteList)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public void RefreshData(DangoCircleQualityData data)
	{
		foreach (UUISprite sprite in SpriteList)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		foreach (KeyValuePair<int, int> item in data.PluginIdMap)
		{
			if (item.Key == 0)
			{
				RefreshMiddleSprite(item.Value);
			}
			else
			{
				RefreshOtherSprite(item.Key, item.Value);
			}
		}
	}

	private void RefreshMiddleSprite(int configId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (configId == 0)
		{
			((UUIItem)QualitySpriteMap[0]).SetUIActive(false);
			return;
		}
		((UUIItem)QualitySpriteMap[0]).SetUIActive(true);
		AbyssItem value = DangoAbyssConfig.Instance.GetDangoItemById(configId).Value;
		int qualityId = value.QualityId;
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(qualityId);
		object obj;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			AbyssQuality valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.AbyssCoreItemFormationBg;
		}
		if (obj == null)
		{
			obj = "";
		}
		SetSpriteByPath((string)obj, QualitySpriteMap[0], setSize: false);
	}

	private void RefreshOtherSprite(int index, int configId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!QualitySpriteMap.TryGetValue(index, out UUISprite value))
		{
			return;
		}
		if (configId == 0)
		{
			((UUIItem)value).SetUIActive(false);
			return;
		}
		((UUIItem)value).SetUIActive(true);
		AbyssItem value2 = DangoAbyssConfig.Instance.GetDangoItemById(configId).Value;
		int qualityId = value2.QualityId;
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(qualityId);
		object obj;
		AbyssQuality valueOrDefault;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.AbyssItemFormationBg;
		}
		if (obj == null)
		{
			obj = "";
		}
		SetSpriteByPath((string)obj, value, setSize: false);
		object obj2;
		if (!abyssQualityById.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj2 = valueOrDefault.AbyssItemFormationBgColor;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		FColor color = FColor.FromHex((string)obj2);
		((UUIItem)value).SetColor(color);
	}
}
