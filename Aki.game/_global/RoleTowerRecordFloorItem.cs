using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerRecordFloorItem : GridProxyAbstract<RoleTowerFloorRecordData>
{
	private static class EChildType
	{
		public const int TxtNum = 0;

		public const int TxtUseTime = 1;

		public const int SprBg = 2;

		public const int SprBgRed = 3;

		public const int PnlContent = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUIItem))
		};
	}

	public override void Refresh(RoleTowerFloorRecordData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorCfg = RoleTowerModel.Instance.GetFloorCfg(data.FloorId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		object textStringId;
		if (!floorCfg.HasValue)
		{
			textStringId = null;
		}
		else
		{
			RoleTowerFloor valueOrDefault = floorCfg.GetValueOrDefault();
			textStringId = valueOrDefault.FloorShortName;
		}
		instance.SetLocalTextNew(text, (string?)textStringId);
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			bool num = !data.IsPlaceholder && data.DeltaTimeMs > 0;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(num, ref val);
			text2.SetText(data.IsPlaceholder ? "--:--:--" : RoleTowerTimeUtil.FormatDeltaHud(data.DeltaTimeMs), true);
		}
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		if (sprite != null)
		{
			bool isPlaceholder = data.IsPlaceholder;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(isPlaceholder, ref val);
		}
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetAlpha(data.IsPlaceholder ? 0.5f : 1f);
		}
	}

	public override object GetKey(RoleTowerFloorRecordData data, int displayIndex)
	{
		return displayIndex;
	}
}
