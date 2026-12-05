using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleHeadItem : GridProxyAbstract<IPinballRoleHeadItemData>
{
	private enum EComponent
	{
		ItemToggle,
		UnSelectedHeadTexture,
		SelectedHeadTexture,
		LockItem,
		RedDotItem,
		TrailItem
	}

	private IPinballRoleHeadItemData? Data;

	public Action<IPinballRoleHeadItemData>? OnSelectCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChangeInternal);
	}

	public override void Refresh(IPinballRoleHeadItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshSelectState(bJumpToLastFrame: true);
		RefreshHeadTexture();
		RefreshLockState();
		RefreshTrailState();
		if (Data.NeedRedDot)
		{
			UnBindRedDot();
			BindRedDot();
			return;
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void RefreshSelectState(bool bJumpToLastFrame)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IPinballRoleHeadItemData? data = Data;
		EToggleState val = (EToggleState)((data != null && data.IsSelected) ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, bJumpToLastFrame);
	}

	public void RefreshHeadTexture()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			PinballRoleConfig roleConfig = Data.RoleConfig;
			string middleIcon = roleConfig.MiddleIcon;
			SetTextureByPath(middleIcon, GetTexture(1));
			SetTextureByPath(middleIcon, GetTexture(2));
		}
	}

	public void RefreshLockState()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			bool isLocked = Data.IsLocked;
			GetItem(3).SetUIActive(isLocked);
			UUITexture texture = GetTexture(1);
			bool flag = isLocked;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
			UUITexture texture2 = GetTexture(2);
			bool flag2 = isLocked;
			val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(flag2, ref val);
		}
	}

	public void RefreshTrailState()
	{
		if (Data != null)
		{
			GetItem(5).SetUIActive(Data.IsTrail);
		}
	}

	public void BindRedDot()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null)
		{
			RedDotController instance = RedDotController.Instance;
			UUIItem? item = GetItem(4);
			PinballRoleConfig roleConfig = Data.RoleConfig;
			instance.BindRedDot(ERedDotName.RedDotPinballRole, item, null, roleConfig.Id);
		}
	}

	public void UnBindRedDot()
	{
		if (Data != null)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotPinballRole, GetItem(4));
		}
	}

	private bool CanExecuteChangeInternal()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (Data == null)
		{
			return false;
		}
		if ((int)GetExtendToggle(0).GetToggleState() == 1 && Data.IsSelected)
		{
			return false;
		}
		return true;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnSelectCallBack?.Invoke(Data);
		}
	}

	protected override void OnDestroy()
	{
		UnBindRedDot();
	}

	public override object GetKey(IPinballRoleHeadItemData data, int displayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleConfig roleConfig = data.RoleConfig;
		return roleConfig.Id;
	}
}
