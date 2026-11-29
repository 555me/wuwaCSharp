using System;
using System.Collections.Generic;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerBurnRoleGrid : GridProxyAbstract<WheelTowerBurnRoleGridContentData>
{
	private enum EComponents
	{
		TitleText,
		Layout,
		GridItem
	}

	private GenericLayout<WheelTowerBurnRoleItem, WheelTowerBurnRoleItemData>? _layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		_layout = new GenericLayout<WheelTowerBurnRoleItem, WheelTowerBurnRoleItemData>((UUILayoutBase)(object)GetGridLayout(1), CreateItem);
		_layout.GetUiAnimController().PlayFromIndex = 1;
	}

	private WheelTowerBurnRoleItem CreateItem()
	{
		return new WheelTowerBurnRoleItem();
	}

	public override void Refresh(WheelTowerBurnRoleGridContentData data, bool isSelected, int gridIndex)
	{
		if (data.Data == null)
		{
			return;
		}
		string title = data.Data.GetTitle();
		UUIText text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!string.IsNullOrEmpty(title));
		}
		if (!string.IsNullOrEmpty(title))
		{
			text.ShowTextNew(title);
		}
		List<WheelTowerBurnRoleGridData> showWheelTowerBurnRoleGridDataList = data.Data.GetShowWheelTowerBurnRoleGridDataList();
		List<WheelTowerBurnRoleItemData> list = new List<WheelTowerBurnRoleItemData>();
		foreach (WheelTowerBurnRoleGridData item in showWheelTowerBurnRoleGridDataList)
		{
			WheelTowerBurnRoleItemData wheelTowerBurnRoleItemData = new WheelTowerBurnRoleItemData();
			wheelTowerBurnRoleItemData.Data = item;
			wheelTowerBurnRoleItemData.CurrentSelectedRoleList = data.CurrentSelectedRoleList;
			wheelTowerBurnRoleItemData.CurrentTagBranchId = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)data.CurrentSelectTagMap, item.GetRole().GetDataId()) ?? (-1);
			wheelTowerBurnRoleItemData.OnToggleCallBack = data.OnToggleCallBack;
			wheelTowerBurnRoleItemData.CanExecuteChangeCallBack = data.CanExecuteChangeCallBack;
			list.Add(wheelTowerBurnRoleItemData);
		}
		_layout.RefreshByData(list, null, data.ShowGridAnimation);
	}
}
