using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerVariationShareTeamItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		FloorToggle,
		BgTexture,
		FloorNumberText,
		StarRootLayout,
		RoleRootLayout,
		PnlLevel,
		QuickPassItem
	}

	private int TowerId = -1;

	private int Star = -1;

	private GenericLayout<TowerStarsSimpleItem, bool>? StarLayout;

	private GenericLayout<TowerRoleSimpleItem, RoleDataWithBranch>? RoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<TowerStarsSimpleItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), InitStarItem);
		RoleLayout = new GenericLayout<TowerRoleSimpleItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(4), InitRoleItem);
		GetExtendToggle(0).ToggleState = (EToggleState)2;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		TowerId = data;
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(data);
		UUIText? text = GetText(2);
		TowerConfig value = towerInfo.Value;
		text.SetText(value.Floor.ToString(), true);
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerId);
		Star = floorData?.Star ?? 0;
		List<bool> list = new List<bool>();
		for (int i = 1; i <= 3; i++)
		{
			list.Add(Star >= i);
		}
		StarLayout.RefreshByData(list);
		List<RoleDataWithBranch> list2 = new List<RoleDataWithBranch>();
		if (floorData != null)
		{
			foreach (TowerRolePb item in floorData.Formation)
			{
				list2.Add(new RoleDataWithBranch(item.RoleId, item.SkillBranchId));
			}
		}
		while (list2.Count < 3)
		{
			list2.Add(new RoleDataWithBranch(0, 0));
		}
		RoleLayout.RefreshByData(list2);
		GetItem(6).SetUIActive(floorData?.IsQuickPass ?? false);
	}

	private TowerStarsSimpleItem InitStarItem()
	{
		return new TowerStarsSimpleItem();
	}

	private TowerRoleSimpleItem InitRoleItem()
	{
		return new TowerRoleSimpleItem();
	}
}
