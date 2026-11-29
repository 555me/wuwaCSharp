using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleLayoutItem : GridProxyAbstract<List<int>>
{
	private GenericLayout<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo> RoleLayout;

	private List<int> RoleList = new List<int>();

	private int? CurrentSelected;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryTeamUpdate, (Delegate)new Action<int>(OnClickSelected));
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryTeamShowAgain, (Action)OnShowAgain);
		RoleLayout = new GenericLayout<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo>((UUILayoutBase)(object)GetGridLayout(2), CreateRoleItem);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryTeamUpdate, (Delegate)new Action<int>(OnClickSelected));
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryTeamShowAgain, (Action)OnShowAgain);
	}

	private RogueBattleMapRoleLayoutGrid CreateRoleItem()
	{
		RogueBattleMapRoleLayoutGrid rogueBattleMapRoleLayoutGrid = new RogueBattleMapRoleLayoutGrid();
		rogueBattleMapRoleLayoutGrid.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return rogueBattleMapRoleLayoutGrid;
	}

	private bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			IRogueBattleMapRoleGridInfo rogueBattleMapRoleGridInfo = (IRogueBattleMapRoleGridInfo)data;
			return CurrentSelected != rogueBattleMapRoleGridInfo.ConfigId;
		}
		return true;
	}

	private void OnClickSelected(int roleId)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		int? currentSelected = CurrentSelected;
		CurrentSelected = (RoleList.Contains(roleId) ? new int?(roleId) : ((int?)null));
		if (currentSelected.HasValue)
		{
			RoleLayout.GetSelectedProxy()?.SetSelected(bSelected: false);
		}
		if (CurrentSelected.HasValue)
		{
			RoleLayout.SelectGridProxy(RoleList.IndexOf(roleId));
			RoleLayout.GetSelectedProxy()?.SetSelected(bSelected: true);
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			RoleController instance = RoleController.Instance;
			RoleInfo value = roleConfig.Value;
			instance.OnSelectedRoleChangeByConfig(roleId, value.SkinId);
		}
	}

	public override void Refresh(List<int> data, bool isSelected, int gridIndex)
	{
		RoleList = data;
		bool flag = RogueBattleModel.Instance.IsRoleGot(data[0]);
		string textStringId = (flag ? "RogueRes_Overall_Role_8" : "RogueRes_Overall_Role_9");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		List<IRogueBattleMapRoleGridInfo> list = new List<IRogueBattleMapRoleGridInfo>();
		foreach (int datum in data)
		{
			RogueBattleMapRoleGridInfo item = new RogueBattleMapRoleGridInfo
			{
				ConfigId = datum,
				IsGain = flag,
				NeedLevel = true
			};
			list.Add(item);
		}
		RoleLayout.RefreshByData(list, () =>
		{
			if (CurrentSelected.HasValue)
			{
				OnClickSelected(CurrentSelected.Value);
			}
		});
	}

	private void OnShowAgain()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelected.HasValue)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurrentSelected.Value);
			RoleController instance = RoleController.Instance;
			int value = CurrentSelected.Value;
			RoleInfo value2 = roleConfig.Value;
			instance.OnSelectedRoleChangeByConfig(value, value2.SkinId);
		}
	}
}
