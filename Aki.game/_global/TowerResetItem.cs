using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerResetItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		RoleTexture,
		CurrentCostItem,
		ChangeToCostItem
	}

	private TowerCostItem? CurrentCostItem;

	private TowerCostItem? ChangeToCostItem;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		CurrentCostItem = new TowerCostItem();
		CurrentCostItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(1)).GetOwner());
		ChangeToCostItem = new TowerCostItem();
		ChangeToCostItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(2)).GetOwner());
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleInfo value = roleConfig.Value;
		SetRoleIcon(value.RoleHeadIcon, GetTexture(0), roleId);
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerModel.Instance.CurrentSelectFloor);
		int roleRemainCost = TowerModel.Instance.GetRoleRemainCost(roleId, floorData.Difficulties);
		CurrentCostItem.Update(roleRemainCost);
		ChangeToCostItem.Update(roleRemainCost + floorData.Cost);
	}
}
