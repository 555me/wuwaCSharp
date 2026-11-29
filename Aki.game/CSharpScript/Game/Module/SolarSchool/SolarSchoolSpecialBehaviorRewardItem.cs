using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSpecialBehaviorRewardItem : GridProxyAbstract<SolarSchoolReward>
{
	private class EComponents
	{
		public const int TexIcon = 0;

		public const int TxtName = 1;

		public const int TxtNum = 2;

		public const int SprScratch = 3;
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
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(SolarSchoolReward data, bool isSelected, int gridIndex)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		SolarSchoolConfig instance = SolarSchoolConfig.Instance;
		ESolarSchoolSecondAttr attr = ESolarSchoolSecondAttr.None;
		string path;
		string name;
		switch ((ESolarSchoolRewardType)data.RewardType)
		{
		default:
			return;
		case ESolarSchoolRewardType.PlayerAttr:
		{
			Nullable attr2 = instance.GetAttr(data.TargetId);
			if (!attr2.HasValue)
			{
				return;
			}
			SolarSchoolAttr value2 = attr2.Value;
			path = value2.IconSmall;
			value2 = attr2.Value;
			name = value2.Name;
			value2 = attr2.Value;
			attr = (ESolarSchoolSecondAttr)value2.AttrType;
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(SolarSchoolGamePlayModel.Instance.PlayerData.IsAttrImportant(attr));
			}
			break;
		}
		case ESolarSchoolRewardType.Item:
		{
			Nullable item = instance.GetItem(data.TargetId);
			if (!item.HasValue)
			{
				return;
			}
			SolarSchoolItem value3 = item.Value;
			path = value3.Icon;
			value3 = item.Value;
			name = value3.Name;
			break;
		}
		case ESolarSchoolRewardType.RoleFavor:
		{
			Nullable role = instance.GetRole(data.TargetId);
			if (!role.HasValue)
			{
				return;
			}
			SolarSchoolRole value = role.Value;
			path = value.HeadIcon;
			value = role.Value;
			name = value.Name;
			break;
		}
		}
		SetTextureByPath(path, GetTexture(0));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), name);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(SolarSchoolUtils.GetAttrDeltaText(attr, data.Value), true);
		}
	}
}
