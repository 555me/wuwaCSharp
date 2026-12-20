using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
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
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		int num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? 0;
		Nullable val = ((num > 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		if (val.HasValue)
		{
			RoleSkin value = val.Value;
			SetRoleIconByRoleIdOrSkinId(value.RoleHeadIcon, texture, roleId, num);
		}
		else
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			RoleInfo value2 = roleConfig.Value;
			SetRoleIcon(value2.RoleHeadIcon, texture, roleId);
		}
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerModel.Instance.CurrentSelectFloor);
		int roleRemainCost = TowerModel.Instance.GetRoleRemainCost(roleId, floorData.Difficulties);
		CurrentCostItem.Update(roleRemainCost);
		ChangeToCostItem.Update(roleRemainCost + floorData.Cost);
	}
}
