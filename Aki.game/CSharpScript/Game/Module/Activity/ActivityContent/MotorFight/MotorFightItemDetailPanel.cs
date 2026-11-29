using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightItemDetailPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextureQuality = 1;

		public const int TextName = 2;

		public const int TextureIcon = 3;

		public const int TextTypeName = 4;

		public const int SpriteTypeIcon = 5;

		public const int TextDesc = 6;

		public const int ItemUnlockPanel = 7;

		public const int TextLockTip = 8;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(MotorFightItemData data)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorFightQuality = MotorFightConfig.Instance.GetMotorFightQuality(data.Quality);
		MotorFightQuality value = motorFightQuality.Value;
		SetTextureByPath(value.DetailCardBg, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		SetTextureByPath(data.BigIcon, GetTexture(3));
		Nullable motorFightItemType = MotorFightConfig.Instance.GetMotorFightItemType(data.Type);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		MotorFightItemType value2 = motorFightItemType.Value;
		instance.SetLocalTextNew(text, value2.Name);
		value2 = motorFightItemType.Value;
		SetSpriteByPath(value2.Icon, GetSprite(5), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), data.Desc, data.DescParams);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnLock);
		}
		if (!data.IsUnLock)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(data.ConditionId);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), conditionGroupHintText);
		}
	}
}
