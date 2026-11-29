using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolShopLikeRoleItem : GridProxyAbstract<int>
{
	private static class EComponent
	{
		public const int Toggle = 0;

		public const int RoleHead = 1;

		public const int FavorState = 2;

		public const int RedDot = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		int favorLevel = SolarSchoolGamePlayModel.Instance.FriendData.GetFavorLevel(roleId);
		string text = ((favorLevel > 0) ? SolarSchoolPopupData.GetFavorLevelIcon(favorLevel, ESolarSchoolFavorIconSize.Small) : string.Empty);
		bool flag = !string.IsNullOrEmpty(text);
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(text, GetTexture(2));
		}
		Nullable role = SolarSchoolConfig.Instance.GetRole(roleId);
		SolarSchoolRole value;
		int num;
		if (role.HasValue)
		{
			value = role.Value;
			num = ((!string.IsNullOrEmpty(value.HeadIcon)) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag2);
		}
		if (flag2)
		{
			value = role.Value;
			SetTextureByPath(value.HeadIcon, GetTexture(1));
		}
	}

	public override object GetKey(int roleId, int displayIndex)
	{
		return roleId;
	}
}
