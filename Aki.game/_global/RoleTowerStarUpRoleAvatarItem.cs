using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerStarUpRoleAvatarItem : GridProxyAbstract<RoleTowerPropAvatarData>
{
	private static class EChildType
	{
		public const int TogAvatar = 0;

		public const int TexRole = 1;

		public const int PnlCost = 2;

		public const int TxtNum = 3;

		public const int PnlUpArrow = 4;

		public const int PnlAvatar = 5;

		public const int PnlEmpty = 6;

		public const int PnlWarning = 7;

		public const int PnlEmptyRole = 8;

		public const int SprBuff = 9;

		public const int SprRoleTrial = 10;
	}

	private int RoleId;

	private Action<int>? ClickCallback;

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(7);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(8);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(10);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public override void Refresh(RoleTowerPropAvatarData data, bool isSelected, int gridIndex)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data.RoleId;
		bool flag = data.RoleId > 0;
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
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUITexture texture = GetTexture(1);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.RoleId);
		if (((texture != null) & flag) && roleConfig.HasValue)
		{
			((UUIItem)texture).SetUIActive(true);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, texture, data.RoleId);
		}
		else if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag && RoleUtils.IsTrialRole(data.RoleId));
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			ClickCallback?.Invoke(RoleId);
		}
	}

	public override object GetKey(RoleTowerPropAvatarData data, int displayIndex)
	{
		return data.RoleId;
	}
}
