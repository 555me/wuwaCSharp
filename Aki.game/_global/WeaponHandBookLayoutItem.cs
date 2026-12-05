using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class WeaponHandBookLayoutItem : UiPanelBase
{
	private class EWeaponHandBookLayoutItemDefine
	{
		public const int Layout = 0;

		public const int Item = 1;
	}

	public Action<UUIExtendToggle, int>? OnClickCallBack;

	private GenericLayout<WeaponHandBookWeaponItem, WeaponHandBookDynamicLayoutItemData>? GridLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIGridLayout)) };
	}

	protected override void OnStart()
	{
		GridLayout = new GenericLayout<WeaponHandBookWeaponItem, WeaponHandBookDynamicLayoutItemData>((UUILayoutBase)(object)GetGridLayout(0), InitItem);
	}

	private WeaponHandBookWeaponItem InitItem()
	{
		return new WeaponHandBookWeaponItem
		{
			OnClickCallBack = OnClickCallBack
		};
	}

	public void Update(List<WeaponHandBookDynamicLayoutItemData> dataList)
	{
		GridLayout?.RefreshByData(dataList, () =>
		{
			foreach (WeaponHandBookWeaponItem item in GridLayout?.GetLayoutItemList() ?? new List<WeaponHandBookWeaponItem>())
			{
				if (item.HandBookId == HandBookModel.Instance.CurrentSelectWeaponHandBookId)
				{
					item.OnSelected(fireEvent: true);
					break;
				}
			}
		});
	}
}
