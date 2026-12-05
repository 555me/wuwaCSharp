using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolInfoFriendHeadItem : GridProxyAbstract<SolarSchoolRoleData>
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int RoleHead = 1;

		public const int FavorState = 2;

		public const int RedDot = 3;
	}

	private SolarSchoolRoleData? Data;

	public Action<SolarSchoolRoleData>? ClickCallback { get; set; }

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
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(SolarSchoolRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(SolarSchoolGamePlayModel.Instance.IsFavorLevelUpPending(data.RoleId));
		}
		UUITexture texture = GetTexture(2);
		string text = ((data.FavorLevel > 0) ? SolarSchoolPopupData.GetFavorLevelIcon(data.FavorLevel, ESolarSchoolFavorIconSize.Small) : string.Empty);
		bool flag = !string.IsNullOrEmpty(text);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag && texture != null)
		{
			SetTextureByPath(text, texture);
		}
		SolarSchoolRole config;
		int num;
		if (!data.IsUnlocked)
		{
			config = data.Config;
			if (!config.IsSpecial)
			{
				num = 0;
				goto IL_00b1;
			}
		}
		config = data.Config;
		num = ((!string.IsNullOrEmpty(config.HeadIcon)) ? 1 : 0);
		goto IL_00b1;
		IL_00b1:
		bool flag2 = (byte)num != 0;
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag2);
		}
		if (flag2)
		{
			config = data.Config;
			SetTextureByPath(config.HeadIcon, GetTexture(1));
		}
		SetSelectedState(isSelected);
	}

	public override void Clear()
	{
		Data = null;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		SolarSchoolRoleData data = Data;
		if ((int)state == 1 && data != null)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			ClickCallback?.Invoke(data);
		}
	}

	private void SetSelectedState(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}
}
