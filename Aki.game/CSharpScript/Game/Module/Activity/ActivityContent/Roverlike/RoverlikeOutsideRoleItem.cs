using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideRoleItem : GridProxyAbstract<RoverlikeOutsideRoleData>
{
	private enum EOutsideRoleComponents
	{
		TogRole,
		TexIcon,
		PnlLock,
		PnlRedDot
	}

	public Action<RoverlikeOutsideRoleData, int>? OnClickCb;

	public Func<RoverlikeOutsideRoleData, int, bool>? IsGridSelected;

	public Func<RoverlikeOutsideRoleData, int, bool>? GetHasRedDot;

	private RoverlikeOutsideRoleData? CurrentData;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(RoverlikeOutsideRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		GridIndex = gridIndex;
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			if (!string.IsNullOrEmpty(data.IconPath))
			{
				SetTextureByPath(data.IconPath, texture);
			}
			bool flag = !data.Unlocked;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.Unlocked);
		}
		bool uIActive = GetHasRedDot?.Invoke(data, gridIndex) ?? data.HasRedDot;
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		bool flag2 = IsGridSelected?.Invoke(data, gridIndex) ?? isSelected;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(flag2 ? 1 : 0), false, false, false);
		}
	}

	public override void Clear()
	{
		CurrentData = null;
	}

	public override object GetKey(RoverlikeOutsideRoleData data, int displayIndex)
	{
		return data.RoleId;
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentData == null)
		{
			return;
		}
		if ((int)state == 1)
		{
			OnClickCb?.Invoke(CurrentData, GridIndex);
			return;
		}
		Func<RoverlikeOutsideRoleData, int, bool>? isGridSelected = IsGridSelected;
		if (isGridSelected != null && isGridSelected(CurrentData, GridIndex))
		{
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				extendToggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
	}
}
