using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GachaPoolDropItem : UiPanelBase
{
	private enum EGachaPoolDropItemDefine
	{
		TxtName
	}

	public GachaPoolDrop? Data;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(Data.ItemId);
		string textStringId = (Data.IsUp ? "GachaDropItemUp" : "GachaPoolDropItemNormal");
		switch (itemDataTypeByConfigId)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			Nullable roleInfoById = GachaConfig.Instance.GetRoleInfoById(Data.ItemId);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(0);
			RoleInfo value2 = roleInfoById.Value;
			instance2.SetLocalTextNew(text2, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value2.Name, (string)null)));
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			Nullable weaponConfigByItemId = WeaponConfig.Instance.GetWeaponConfigByItemId(Data.ItemId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			WeaponConf value = weaponConfigByItemId.Value;
			instance.SetLocalTextNew(text, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(ConfigMultiTextLang.GetLocalTextNew(value.WeaponName, (string)null)));
			break;
		}
		}
	}
}
