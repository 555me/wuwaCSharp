using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapRoleListPanel : UiPanelBase
{
	private GenericScrollViewNew<RogueBattleMapRoleLayoutItem, List<int>>? ScrollView;

	private int CurrentSelectedId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollViewNew<RogueBattleMapRoleLayoutItem, List<int>>(GetScrollViewWithScrollbar(0), CreateLoopItem);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void BindEvent()
	{
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryTeamUpdate, (Delegate)new Action<int>(OnSelectedItem));
	}

	public void UnbindEvent()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryTeamUpdate, (Delegate)new Action<int>(OnSelectedItem));
	}

	protected override void OnBeforeShow()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResBondRole>? allRogueResBondRole = RogueBattleConfig.Instance.GetAllRogueResBondRole();
		List<List<int>> list = new List<List<int>>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
		List<int> trailRole = ActivityPermanentRogueModel.Instance.GetTrailRole(newSeasonId, ERogueResTrialType.Static);
		List<int> trailRole2 = ActivityPermanentRogueModel.Instance.GetTrailRole(newSeasonId, ERogueResTrialType.Dynamic);
		foreach (RogueResBondRole item in allRogueResBondRole)
		{
			RogueResBondRole current = item;
			int roleId = current.RoleId;
			if (RogueBattleModel.Instance.IsRoleGot(roleId))
			{
				list2.Add(roleId);
				continue;
			}
			if (RogueBattleModel.Instance.IsRoleGot(current.TrialRoleId))
			{
				list2.Add(current.TrialRoleId);
				continue;
			}
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(current.TrialRoleId);
			if (!RoleModel.Instance.IsMainRole(baseRoleId))
			{
				if (trailRole.Contains(current.TrialRoleId) || trailRole2.Contains(current.TrialRoleId))
				{
					list3.Add(current.TrialRoleId);
				}
				else
				{
					list3.Add(roleId);
				}
			}
		}
		if (list2.Count > 0)
		{
			CurrentSelectedId = ((CurrentSelectedId != 0) ? CurrentSelectedId : list2[0]);
			list.Add(list2);
		}
		RogueBattleModel.Instance.SummaryRoleList = list2;
		if (list3.Count > 0)
		{
			CurrentSelectedId = ((CurrentSelectedId != 0) ? CurrentSelectedId : list3[0]);
			list.Add(list3);
		}
		ScrollView.RefreshByData(list, () =>
		{
			if (CurrentSelectedId != 0)
			{
				EventSystem.Instance.Emit(EEventName.RogueResMapSummaryTeamUpdate, CurrentSelectedId);
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView = null;
	}

	private RogueBattleMapRoleLayoutItem CreateLoopItem()
	{
		return new RogueBattleMapRoleLayoutItem();
	}

	private void OnSelectedItem(int roleId)
	{
		CurrentSelectedId = roleId;
	}
}
