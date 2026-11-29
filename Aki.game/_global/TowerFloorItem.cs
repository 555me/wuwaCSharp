using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerFloorItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		FloorToggle,
		BgTexture,
		FloorNumberText,
		StarRootLayout,
		RoleRootLayout,
		LockToggle,
		QuickPassItem
	}

	private Action<int, bool>? OnClickToggleHandle;

	private int TowerId = -1;

	private bool IsLock;

	private int Star = -1;

	private GenericLayout<TowerStarsSimpleItem, bool>? StarLayout;

	private GenericLayout<TowerRoleSimpleItem, RoleDataWithBranch>? RoleLayout;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		StarLayout = new GenericLayout<TowerStarsSimpleItem, bool>((UUILayoutBase)(object)GetHorizontalLayout(3), InitStarItem);
		RoleLayout = new GenericLayout<TowerRoleSimpleItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(4), InitRoleItem);
		SetToggleState((EToggleState)0);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		TowerId = data;
		IsLock = !TowerModel.Instance.GetFloorIsUnlock(TowerId);
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(data).Value;
		GetText(2).SetText(value.Floor.ToString(), true);
		TowerFloorInfo floorData = TowerModel.Instance.GetFloorData(TowerId);
		Star = floorData?.Star ?? 0;
		List<bool> list = new List<bool>();
		for (int i = 1; i <= 3; i++)
		{
			list.Add(Star >= i);
		}
		StarLayout.RefreshByData(list);
		List<RoleDataWithBranch> list2 = new List<RoleDataWithBranch>();
		if (floorData != null)
		{
			foreach (TowerRolePb item in floorData.Formation)
			{
				list2.Add(new RoleDataWithBranch(item.RoleId, item.SkillBranchId));
			}
		}
		while (list2.Count < 3)
		{
			list2.Add(new RoleDataWithBranch(0, 0));
		}
		RoleLayout.RefreshByData(list2);
		SetTextureByPath(value.ItemBgPath, GetTexture(1));
		if (IsLock)
		{
			GetExtendToggle(5).SetToggleState((EToggleState)2, false, false, false);
		}
		else
		{
			GetExtendToggle(5).SetToggleState((EToggleState)0, false, false, false);
		}
		if (TowerModel.Instance.DefaultFloor == data)
		{
			SetToggleState((EToggleState)1);
		}
		GetItem(6).SetUIActive(floorData?.IsQuickPass ?? false);
	}

	public void BindOnClickToggle(Action<int, bool> onClickToggle)
	{
		OnClickToggleHandle = onClickToggle;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		if (OnClickToggleHandle != null && (int)state == 1)
		{
			OnClickToggleHandle(TowerId, IsLock);
		}
	}

	protected override void OnBeforeDestroy()
	{
		OnClickToggleHandle = null;
		StarLayout = null;
		RoleLayout = null;
	}

	private TowerStarsSimpleItem InitStarItem()
	{
		return new TowerStarsSimpleItem();
	}

	private TowerRoleSimpleItem InitRoleItem()
	{
		return new TowerRoleSimpleItem();
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, false, false, false);
	}
}
