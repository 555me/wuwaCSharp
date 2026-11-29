using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Module.InstanceDungeon;

public class MatchPanelComponent
{
	private readonly Func<List<FormationRoleSlot>> GetRoleSlots;

	public MatchPanelComponent(Func<List<FormationRoleSlot>> getRoleSlots)
	{
		GetRoleSlots = getRoleSlots;
	}

	public void Refresh(bool isMatching)
	{
		List<FormationRoleSlot> list = GetRoleSlots();
		if (!isMatching)
		{
			foreach (FormationRoleSlot item in list)
			{
				item.IsDragDisabled = false;
				item.SetMatchState(isMatching: false);
			}
			return;
		}
		foreach (FormationRoleSlot item2 in list)
		{
			item2.IsDragDisabled = true;
		}
		BattleTeamModel instance = BattleTeamModel.Instance;
		List<BattleRoleSlotData> allSlots = instance.GetAllSlots();
		List<FormationRoleSlot> list2 = new List<FormationRoleSlot>();
		int? leaderPlayerId = instance.LeaderPlayerId;
		bool flag = false;
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData battleRoleSlotData = ((i - 1 < allSlots.Count) ? allSlots[i - 1] : null);
			FormationRoleSlot formationRoleSlot = ((i - 1 < list.Count) ? list[i - 1] : null);
			if (battleRoleSlotData == null || formationRoleSlot == null)
			{
				continue;
			}
			BattleRoleData roleData = battleRoleSlotData.RoleData;
			if (roleData == null)
			{
				list2.Add(formationRoleSlot);
			}
			else if (roleData.PlayerId == leaderPlayerId)
			{
				if (flag)
				{
					list2.Add(formationRoleSlot);
				}
				else
				{
					flag = true;
				}
			}
		}
		int needMatchSize = InstanceDungeonModel.Instance.GetNeedMatchSize();
		InstanceDungeonEntranceModel entranceModel = InstanceDungeonEntranceModel.Instance;
		int matchingTime = entranceModel.MatchingTime;
		HashSet<FormationRoleSlot> hashSet = new HashSet<FormationRoleSlot>();
		for (int j = 0; j < needMatchSize; j++)
		{
			if (list2.Count != 0)
			{
				FormationRoleSlot formationRoleSlot2 = list2[list2.Count - 1];
				list2.RemoveAt(list2.Count - 1);
				hashSet.Add(formationRoleSlot2);
				formationRoleSlot2.SetMatchTime(matchingTime);
			}
		}
		foreach (FormationRoleSlot item3 in list)
		{
			item3.SetMatchState(hashSet.Contains(item3));
		}
		entranceModel.MatchingTime = 0;
		entranceModel.OnStopTimer = () => !entranceModel.EditBattleTeamMatching;
		InstanceDungeonEntranceController.Instance.StartMatchTimer(MatchHandle);
	}

	private void MatchHandle()
	{
		int matchingTime = InstanceDungeonEntranceModel.Instance.MatchingTime;
		foreach (FormationRoleSlot item in GetRoleSlots())
		{
			item.SetMatchTime(matchingTime);
		}
	}
}
