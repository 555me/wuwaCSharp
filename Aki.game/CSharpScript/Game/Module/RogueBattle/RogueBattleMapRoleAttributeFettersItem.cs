using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleAttributeFettersItem : UiPanelBase
{
	private GenericLayout<RougeBattleAttributeFetterItem, IRogueBattleMapAttrFettersInfo>? FettersLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		FettersLayout = new GenericLayout<RougeBattleAttributeFetterItem, IRogueBattleMapAttrFettersInfo>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateElement);
	}

	private RougeBattleAttributeFetterItem CreateElement()
	{
		return new RougeBattleAttributeFetterItem();
	}

	protected override void OnBeforeDestroy()
	{
		FettersLayout = null;
	}

	public void Refresh(int roleId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		bool flag = RogueBattleModel.Instance.IsRoleGot(roleId);
		int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
		Nullable rogueResBondRole = RogueBattleConfig.Instance.GetRogueResBondRole(baseRoleId);
		List<IRogueBattleMapAttrFettersInfo> list = new List<IRogueBattleMapAttrFettersInfo>();
		RogueResBondRole value = rogueResBondRole.Value;
		foreach (int item2 in value.BondIdsIter())
		{
			RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(item2);
			Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(item2);
			int num = ((roleBondDataById != null) ? roleBondDataById.Level : 0);
			RogueBattleMapAttrFettersInfo rogueBattleMapAttrFettersInfo = new RogueBattleMapAttrFettersInfo
			{
				ConfigId = item2,
				Level = num,
				IsUnlock = (flag && roleBondDataById != null)
			};
			int value3;
			if (roleBondDataById != null)
			{
				RogueResBond value2 = rogueResBond.Value;
				value3 = ((num == value2.StarMapLength) ? 1 : 0);
			}
			else
			{
				value3 = 0;
			}
			rogueBattleMapAttrFettersInfo.IsMaxLevel = (byte)value3 != 0;
			RogueBattleMapAttrFettersInfo item = rogueBattleMapAttrFettersInfo;
			list.Add(item);
		}
		FettersLayout?.RefreshByData(list);
	}
}
