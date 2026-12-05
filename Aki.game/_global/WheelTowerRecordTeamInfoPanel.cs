using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerRecordTeamInfoPanel : UiPanelBase
{
	private GenericLayout<WheelTowerRecordRoleGridItem, RoleDataWithBranch>? RoleLayout;

	private GenericLayout<WheelTowerBuffGridItem, int>? BuffLayout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RoleLayout = new GenericLayout<WheelTowerRecordRoleGridItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateRoleItem);
		BuffLayout = new GenericLayout<WheelTowerBuffGridItem, int>((UUILayoutBase)(object)GetHorizontalLayout(2), () => new WheelTowerBuffGridItem());
	}

	public void Refresh()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		NewTowerClimbingLevelRecord currentLevelRecord = instance.GetCurrentLevelRecord();
		int selectedRound = instance.SelectedRound;
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		foreach (RoleSaveInfo roleSaveInfo in currentLevelRecord.TeamChallengeInfos[selectedRound].RoleSaveInfos)
		{
			list.Add(new RoleDataWithBranch(roleSaveInfo.RoleId, roleSaveInfo.SkillBranchId));
		}
		RoleLayout?.RefreshByData(list);
		BuffLayout?.RefreshByData(instance.GetRoundSelectBuffList(instance.SelectedRound));
	}

	private WheelTowerRecordRoleGridItem CreateRoleItem()
	{
		return new WheelTowerRecordRoleGridItem();
	}
}
