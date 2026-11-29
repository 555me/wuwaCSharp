using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerSettlementRoleItem : GridProxyAbstract<RoleDataWithBranch>
{
	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		int roleId = data.RoleId;
		bool flag = roleId > 0;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		if (!flag)
		{
			UUIItem? item3 = GetItem(9);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			return;
		}
		WheelTowerModel instance = WheelTowerModel.Instance;
		bool flag2 = instance.IsTemplateRole(roleId);
		int num = instance.TryGetRealRoleId(roleId);
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(num);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(num);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleInfo value = roleConfig.Value;
		string card = value.Card;
		if (!flag2 && roleSkinDataByRoleId != null)
		{
			RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
			card = roleSkinConfig.Card;
		}
		UUITexture textureRole = GetTexture(1);
		if (textureRole != null)
		{
			((UUIItem)textureRole).SetUIActive(false);
			string path = card;
			UUITexture texture = textureRole;
			value = roleConfig.Value;
			SetRoleIconByRoleIdOrSkinId(path, texture, num, value.SkinId, (bool _) =>
			{
				((UUIItem)textureRole).SetUIActive(true);
			});
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(4);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			RefreshSkillBranchTag(roleId, data);
		}
	}

	private void RefreshSkillBranchTag(int roleId, RoleDataWithBranch data)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(9);
		if (item != null)
		{
			bool uIActive = data.SkillBranchId > 0;
			item.SetUIActive(uIActive);
			int num = ((data.SkillBranchIndex == 1) ? 180 : 0);
			FVector val = new FVector(0f, (float)num, 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			item.SetUIRelativeRotation(ref val2);
		}
	}
}
