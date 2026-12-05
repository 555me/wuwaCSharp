using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeaponResonanceItem : UiPanelBase
{
	private enum EWeaponResonanceItemDefine
	{
		FromText,
		DescribeText,
		LevelText,
		SkillText,
		WeaponSprite
	}

	public WeaponResonanceItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void UpdateItem(WeaponDataBase data)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponConfig = data.GetWeaponConfig();
		LguiUtil.Instance.SetLocalText(GetText(2), "WeaponResonanceItemLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(data.GetResonanceLevel()));
		WeaponConfig instance = WeaponConfig.Instance;
		WeaponConf val = weaponConfig.Value;
		Nullable weaponResonanceConfig = instance.GetWeaponResonanceConfig(val.ResonId, data.GetResonanceLevel());
		((UUIItem)GetText(1)).SetUIActive(weaponResonanceConfig.HasValue);
		((UUIItem)GetText(3)).SetUIActive(weaponResonanceConfig.HasValue);
		if (weaponResonanceConfig.HasValue)
		{
			UUIText? text = GetText(3);
			WeaponConfig instance2 = WeaponConfig.Instance;
			WeaponReson value = weaponResonanceConfig.Value;
			text.SetText(instance2.GetWeaponResonanceDesc(value.Name), true);
		}
		LguiUtil instance3 = LguiUtil.Instance;
		UUIText? text2 = GetText(0);
		val = data.GetItemConfig();
		instance3.SetLocalTextNew(text2, val.BgDescription);
		string[] weaponConfigDescParams = WeaponModel.Instance.GetWeaponConfigDescParams(weaponConfig.Value, data.GetResonanceLevel());
		LguiUtil instance4 = LguiUtil.Instance;
		UUIText? text3 = GetText(1);
		val = weaponConfig.Value;
		instance4.SetLocalTextNew(text3, val.Desc, weaponConfigDescParams);
		val = weaponConfig.Value;
		int weaponType = val.WeaponType;
		foreach (Mapping weaponConf in MappingConfig.Instance.GetWeaponConfList())
		{
			Mapping current = weaponConf;
			if (weaponType == current.Value)
			{
				SetSpriteByPath(current.Icon, GetSprite(4), setSize: false);
				break;
			}
		}
	}
}
