using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleAttributeBuffsItem : UiPanelBase
{
	private GenericLayout<RougeBattleAttributeBuffItem, int>? BuffsLayout;

	private List<int> BuffList = new List<int>();

	private int RoleId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		BuffsLayout = new GenericLayout<RougeBattleAttributeBuffItem, int>((UUILayoutBase)(object)GetGridLayout(1), CreateElement);
	}

	private RougeBattleAttributeBuffItem CreateElement()
	{
		return new RougeBattleAttributeBuffItem
		{
			OnClickCall = OnClickBuff
		};
	}

	protected override void OnBeforeDestroy()
	{
		BuffsLayout = null;
	}

	public void Refresh(int roleId)
	{
		RoleId = roleId;
		int incIdByRoleId = RogueBattleModel.Instance.GetIncIdByRoleId(roleId);
		RepeatedField<int> roleAffixs = RogueBattleModel.Instance.GetRoleInfoById(incIdByRoleId).RoleAffixs;
		if (roleAffixs.Count == 0)
		{
			UUIItem? item = GetItem(3);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			BuffsLayout.GetRootUiItem().SetUIActive(false);
			return;
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		BuffsLayout.GetRootUiItem().SetUIActive(true);
		BuffsLayout?.RefreshByData((IReadOnlyList<int>)roleAffixs);
		BuffList = new List<int>((IEnumerable<int>)roleAffixs);
	}

	private void OnClickBuff(int buffId)
	{
		RogueBattleRoleAffixDetailOpenParam param = new RogueBattleRoleAffixDetailOpenParam
		{
			Index = BuffList.IndexOf(buffId),
			AffixIds = BuffList,
			RoleId = RoleId
		};
		UiManager.Instance.OpenView(EUiViewName.RogueBattleRoleAffixDetailView, param);
	}
}
