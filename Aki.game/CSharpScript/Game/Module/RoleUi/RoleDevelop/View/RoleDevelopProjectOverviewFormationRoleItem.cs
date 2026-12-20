using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopProjectOverviewFormationRoleItem : UiPanelBase
{
	private enum EComponentType
	{
		RoleIconTexture,
		SkillBranchSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int roleId, int skillBranchId, bool isSmallIcon = false)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((roleId != 0) ? RoleConfig.Instance.GetRoleConfig(roleId) : ((Nullable)null));
		if (!val.HasValue)
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		UUITexture iconTexture = GetTexture(0);
		((UUIItem)iconTexture).SetUIActive(false);
		RoleInfo value;
		string text;
		if (!isSmallIcon)
		{
			value = val.Value;
			text = value.RoleHeadIconCircle;
		}
		else
		{
			value = val.Value;
			text = value.Card;
		}
		string path = text;
		SetRoleIcon(path, iconTexture, roleId, null, (bool _) =>
		{
			((UUIItem)iconTexture).SetUIActive(true);
		});
		RefreshSkillBranch(roleId, skillBranchId);
	}

	private void RefreshSkillBranch(int roleId, int skillBranchId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(1);
		int num = ((skillBranchId > 0) ? RoleModel.Instance.GetRoleBranchIndexById(roleId, skillBranchId) : (-1));
		((UUIItem)sprite).SetUIActive(num >= 0);
		if (num >= 0)
		{
			FVector val = new FVector((float)((num == 0) ? 1 : (-1)), 1f, 1f);
			((UUIItem)sprite).SetUIRelativeScale3D(ref val);
		}
	}
}
