using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoRoleItem : GridProxyAbstract<int>
{
	private enum EComponents
	{
		BtnRoot,
		TextureRole
	}

	public Action<int> OnBtnClickCallback = (int index) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnClick)) };
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (roleId == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		int? num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId();
		if (!num.HasValue || num.Value == 0)
		{
			RoleInfo value = ConfigRoleInfoById.GetConfig(roleId, true).Value;
			num = value.SkinId;
		}
		Nullable config = ConfigRoleSkinById.GetConfig(num.Value, true);
		RoleSkin value2 = config.Value;
		SetTextureByPath(value2.RoleHeadIcon, texture);
		((UUIItem)texture).SetUIActive(true);
	}

	private void OnBtnClick()
	{
		OnBtnClickCallback(GridIndex);
	}
}
