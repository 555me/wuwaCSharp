using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class SmallItemGridMechaComponent : SmallItemGridComponent
{
	private enum EComponent
	{
		SprIconParts,
		SprIconArea
	}

	protected override string? GetResourceId()
	{
		return "UiItem_ItemBaseBMechaSection";
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite))
		};
	}

	protected override void OnRefresh(object? tempData)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		SmallItemGridMechaComponentParams smallItemGridMechaComponentParams = (SmallItemGridMechaComponentParams)tempData;
		SetActive(visibility: true);
		Nullable partTypeConfig = MechaSystemConfig.Instance.GetPartTypeConfig((int)smallItemGridMechaComponentParams.PartType);
		object obj;
		if (!partTypeConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaPartType valueOrDefault = partTypeConfig.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		string text = (string)obj;
		TrySetSpriteByPath(string.IsNullOrWhiteSpace(text) ? null : text, GetSprite(0), setSize: true);
		if (smallItemGridMechaComponentParams.ZoneId > 0)
		{
			Nullable dyeZoneConfig = MechaSystemConfig.Instance.GetDyeZoneConfig(smallItemGridMechaComponentParams.ZoneId);
			object obj2;
			if (!dyeZoneConfig.HasValue)
			{
				obj2 = null;
			}
			else
			{
				MechaDyeZone valueOrDefault2 = dyeZoneConfig.GetValueOrDefault();
				obj2 = valueOrDefault2.Icon;
			}
			string text2 = (string)obj2;
			TrySetSpriteByPath(string.IsNullOrWhiteSpace(text2) ? null : text2, GetSprite(1), setSize: true);
		}
		else
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
	}

	public override EItemGridComponentLayoutLevel GetLayoutLevel()
	{
		return EItemGridComponentLayoutLevel.Bottom;
	}
}
