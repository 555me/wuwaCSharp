using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerPropAvatarItem : GridProxyAbstract<RoleTowerPropAvatarData>
{
	private static class EChildType
	{
		public const int TogAvatar = 0;

		public const int TexIcon = 1;

		public const int PnlLock = 2;

		public const int UiItemItemTagNew = 3;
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
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(RoleTowerPropAvatarData data, bool isSelected, int gridIndex)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		RoleId = data.RoleId;
		UUITexture texture = GetTexture(1);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.RoleId);
		if (texture != null && roleConfig.HasValue)
		{
			((UUIItem)texture).SetUIActive(true);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, texture, data.RoleId);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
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
