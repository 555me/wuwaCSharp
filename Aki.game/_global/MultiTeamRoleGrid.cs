using System;
using System.Collections.Generic;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MultiTeamRoleGrid : GridProxyAbstract<MultiTeamRoleGridContentData>
{
	private enum EComponents
	{
		TitleText,
		Layout,
		GridItem
	}

	private GenericLayout<RoleGrid, RoleGridContentData>? Layout;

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
		Layout = new GenericLayout<RoleGrid, RoleGridContentData>((UUILayoutBase)(object)GetGridLayout(1), CreateItem);
		Layout.GetUiAnimController().PlayFromIndex = 1;
	}

	private RoleGrid CreateItem()
	{
		return new RoleGrid();
	}

	public override void Refresh(MultiTeamRoleGridContentData data, bool isSelected, int gridIndex)
	{
		if (data.Data == null)
		{
			return;
		}
		GetText(0).ShowTextNew(data.Data.GetTitle());
		List<MultiTeamRoleGridData> showMultiTeamRoleGridDataList = data.Data.GetShowMultiTeamRoleGridDataList();
		List<RoleGridContentData> list = new List<RoleGridContentData>();
		foreach (MultiTeamRoleGridData item in showMultiTeamRoleGridDataList)
		{
			RoleGridContentData roleGridContentData = new RoleGridContentData();
			roleGridContentData.Data = item;
			roleGridContentData.CurrentSelectedRoleList = data.CurrentSelectedRoleList;
			roleGridContentData.IsSingleSelect = data.IsSingleSelect;
			roleGridContentData.CurrentTagBranchId = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)data.CurrentSelectTagMap, item.GetRole().GetDataId()) ?? (-1);
			roleGridContentData.OnToggleCallBack = data.OnToggleCallBack;
			roleGridContentData.CanExecuteChangeCallBack = data.CanExecuteChangeCallBack;
			list.Add(roleGridContentData);
		}
		Layout.RefreshByData(list, null, data.ShowGridAnimation);
	}
}
