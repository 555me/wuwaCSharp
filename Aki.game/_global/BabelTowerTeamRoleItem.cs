using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerTeamRoleItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int BgSprite = 1;

		public const int RoleTexture = 2;

		public const int TagSprite = 3;
	}

	private int RoleId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data;
		if (data == 0)
		{
			((UUIItem)GetTexture(2)).SetUIActive(false);
			((UUIItem)GetSprite(3)).SetUIActive(false);
			return;
		}
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(data);
		if (roleDataBase != null)
		{
			int roleSkinId = roleDataBase.GetRoleSkinId();
			string roleHeadIconCircle;
			if (roleSkinId > 0)
			{
				RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
				roleHeadIconCircle = value.RoleHeadIconCircle;
			}
			else
			{
				RoleInfo roleConfig = roleDataBase.GetRoleConfig();
				roleHeadIconCircle = roleConfig.RoleHeadIconCircle;
			}
			SetTextureShowUntilLoaded(roleHeadIconCircle, GetTexture(2));
		}
		RefreshSkillBranchIcon();
	}

	public void RefreshSkillBranchIcon()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(RoleId);
		bool flag = roleSkillBranchIndexInCurrentGamePlay > -1;
		((UUIItem)GetSprite(3)).SetUIActive(flag);
		if (flag)
		{
			bool flag2 = roleSkillBranchIndexInCurrentGamePlay == 0;
			FVector val = new FVector(0f, (float)((!flag2) ? 180 : 0), 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			((UUIItem)GetSprite(3)).SetUIRelativeRotation(ref val2);
		}
	}
}
