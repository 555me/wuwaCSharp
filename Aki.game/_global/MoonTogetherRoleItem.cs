using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MoonTogetherRoleItem : UiPanelBase
{
	private class EMoonTogetherRoleItem
	{
		public const int Toggle = 0;

		public const int EmptyTexture = 1;

		public const int RoleIconTexture = 2;

		public const int BathNumPanel = 3;

		public const int BathNumText = 4;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshRoleInfo(int roleId)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (roleId <= 0)
		{
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			return;
		}
		UUITexture? texture3 = GetTexture(1);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(false);
		}
		UUITexture? texture4 = GetTexture(2);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(true);
		}
		int roleSkinId = RoleModel.Instance.GetRoleInstanceById(roleId).GetRoleSkinId();
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(roleSkinId).Value;
		string roleHeadIconCircle = value.RoleHeadIconCircle;
		SetRoleSkinIcon(roleHeadIconCircle, GetTexture(2), roleSkinId, null, OnSetRoleSkinIcon);
	}

	private void OnSetRoleSkinIcon(bool success)
	{
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}
}
