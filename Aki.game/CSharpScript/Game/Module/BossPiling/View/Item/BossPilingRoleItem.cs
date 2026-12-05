using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BossPiling.View.Item;

public class BossPilingRoleItem : GridProxyAbstract<BossPilingTeamRoleInfo>
{
	private enum ERole
	{
		Btn,
		SpriteIcon,
		TexRole,
		SpriteTag
	}

	protected int RoleId;

	public Action<int, int>? OnClickedCb;

	private readonly Rotator TagRotation = Rotator.Create();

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
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	public override void Refresh(BossPilingTeamRoleInfo data, bool isSelected, int gridIndex)
	{
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data.RoleId;
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(RoleId == 0);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(RoleId != 0);
		}
		if (RoleId == 0)
		{
			UUISprite? sprite2 = GetSprite(3);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(false);
			}
			return;
		}
		if (RoleConfig.Instance.IsTrialRole(RoleId))
		{
			SetRoleIcon("", GetTexture(2), RoleId);
		}
		else
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
			SetRoleIconByRoleIdOrSkinId("", GetTexture(2), RoleId, roleDataById.GetRoleSkinId());
		}
		bool flag = RoleModel.Instance.IsRoleHasBranch(RoleId);
		UUISprite? sprite3 = GetSprite(3);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(flag);
		}
		if (flag)
		{
			int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(RoleId, data.TagId);
			TagRotation.Yaw = ((roleBranchIndexById != 0) ? 180 : 0);
			UUISprite? sprite4 = GetSprite(3);
			if (sprite4 != null)
			{
				FRotator val = TagRotation.ToUeRotator();
				((UUIItem)sprite4).SetUIRelativeRotation(ref val);
			}
		}
	}

	private void OnClicked()
	{
		OnClickedCb?.Invoke(RoleId, GridIndex);
	}
}
