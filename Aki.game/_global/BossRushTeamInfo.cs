using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

public class BossRushTeamInfo
{
	public int ActivityId;

	private BossRushLevelDetailInfo? CurrentSelectLevelDetailInfo;

	private List<BossRushBuffInfo> CurrentSelectBuff = new List<BossRushBuffInfo>();

	private readonly List<BossRushBuffInfo> CurrentOptionBuff = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> PrepareSelectBuff = new List<BossRushBuffInfo>();

	private readonly List<BossRushBuffInfo> CurrentSelectScoreBuff = new List<BossRushBuffInfo>();

	private readonly List<BossRushBuffInfo> CurrentOptionScoreBuff = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> PrepareSelectScoreBuff = new List<BossRushBuffInfo>();

	private List<int> CurrentTeamMembers = new List<int>();

	public BossRushLevelDetailInfo? LevelInfo;

	public BossRushLevelDetailInfo? GetCurrentSelectLevel()
	{
		return CurrentSelectLevelDetailInfo;
	}

	public List<BossRushBuffInfo> GetCurrentSelectBuff()
	{
		return CurrentSelectBuff;
	}

	public List<BossRushBuffInfo> GetPrepareSelectBuff()
	{
		return PrepareSelectBuff;
	}

	public List<BossRushBuffInfo> GetCurrentSelectScoreBuff()
	{
		return CurrentSelectScoreBuff;
	}

	public List<BossRushBuffInfo> GetCurrentOptionScoreBuff()
	{
		return CurrentOptionScoreBuff;
	}

	public List<BossRushBuffInfo> GetPrepareSelectScoreBuff()
	{
		return PrepareSelectScoreBuff;
	}

	public int[] GetCurrentTeamMembers()
	{
		return CurrentTeamMembers.ToArray();
	}

	public void SetCurrentSelectLevel(BossRushLevelDetailInfo info)
	{
		CurrentSelectLevelDetailInfo = info;
	}

	public void InitLevelBuff(BossRushBuffInfo[] buff, BossRushBuffInfo[] unlockBuffs, BossRushBuffInfo[] optionBuffs, BossRushBuffInfo[] scoreBuffs, BossRushBuffInfo[] allScoreBuffs)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		CurrentSelectBuff = new List<BossRushBuffInfo>();
		BossRushBuffInfo[] array = buff;
		foreach (BossRushBuffInfo bossRushBuffInfo in array)
		{
			BossRushBuffInfo bossRushBuffInfo2 = new BossRushBuffInfo();
			bossRushBuffInfo2.BuffId = bossRushBuffInfo.BuffId;
			bossRushBuffInfo2.Slot = bossRushBuffInfo.Slot;
			bossRushBuffInfo2.ChangeAble = bossRushBuffInfo.ChangeAble;
			bossRushBuffInfo2.State = bossRushBuffInfo.State;
			CurrentSelectBuff.Add(bossRushBuffInfo2);
		}
		array = buff;
		foreach (BossRushBuffInfo bossRushBuffInfo3 in array)
		{
			if (bossRushBuffInfo3.BuffId > 0)
			{
				CurrentOptionBuff.Add(bossRushBuffInfo3);
			}
		}
		array = unlockBuffs;
		foreach (BossRushBuffInfo bossRushBuffInfo4 in array)
		{
			if (bossRushBuffInfo4.BuffId > 0)
			{
				CurrentOptionBuff.Add(bossRushBuffInfo4);
			}
		}
		array = optionBuffs;
		foreach (BossRushBuffInfo bossRushBuffInfo5 in array)
		{
			if (bossRushBuffInfo5.BuffId > 0)
			{
				CurrentOptionBuff.Add(bossRushBuffInfo5);
			}
		}
		array = scoreBuffs;
		foreach (BossRushBuffInfo bossRushBuffInfo6 in array)
		{
			BossRushBuffInfo bossRushBuffInfo7 = new BossRushBuffInfo();
			bossRushBuffInfo7.BuffId = bossRushBuffInfo6.BuffId;
			bossRushBuffInfo7.Slot = bossRushBuffInfo6.Slot;
			bossRushBuffInfo7.ChangeAble = bossRushBuffInfo6.ChangeAble;
			bossRushBuffInfo7.State = bossRushBuffInfo6.State;
			CurrentSelectScoreBuff.Add(bossRushBuffInfo7);
		}
		array = allScoreBuffs;
		foreach (BossRushBuffInfo bossRushBuffInfo8 in array)
		{
			if (bossRushBuffInfo8.BuffId > 0)
			{
				CurrentOptionScoreBuff.Add(bossRushBuffInfo8);
			}
		}
	}

	public BossRushBuffInfo? GetIndexBuff(int index)
	{
		if (index >= CurrentSelectBuff.Count)
		{
			return null;
		}
		return CurrentSelectBuff[index];
	}

	public List<BossRushBuffInfo> GetOptionBuff()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		List<BossRushBuffInfo> list = new List<BossRushBuffInfo>();
		if (BossRushModel.Instance.CurrentSelectBuffTabName == EBuffTabName.Normal)
		{
			foreach (BossRushBuffInfo item in CurrentOptionBuff)
			{
				if (((item.BuffId > 0 && (int)item.State == 2) || item.Slot < 0) && !list.Exists((BossRushBuffInfo x) => x.BuffId == item.BuffId))
				{
					list.Add(item);
				}
			}
		}
		else
		{
			foreach (BossRushBuffInfo item2 in CurrentOptionScoreBuff)
			{
				if (!list.Exists((BossRushBuffInfo x) => x.BuffId == item2.BuffId))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public void InitPrepareSelectBuff()
	{
		PrepareSelectBuff = new List<BossRushBuffInfo>();
		foreach (BossRushBuffInfo item in CurrentSelectBuff)
		{
			PrepareSelectBuff.Add(item);
		}
	}

	public void InitPrepareSelectScoreBuff()
	{
		PrepareSelectScoreBuff = new List<BossRushBuffInfo>();
		foreach (BossRushBuffInfo item in CurrentSelectScoreBuff)
		{
			PrepareSelectScoreBuff.Add(item);
		}
	}

	public void SetIndexPrepareSelectBuff(int index, BossRushBuffInfo buff)
	{
		if (index < PrepareSelectBuff.Count)
		{
			PrepareSelectBuff[index] = buff;
			return;
		}
		while (PrepareSelectBuff.Count <= index)
		{
			PrepareSelectBuff.Add(new BossRushBuffInfo());
		}
		PrepareSelectBuff[index] = buff;
	}

	public BossRushBuffInfo? GetIndexPrepareSelectBuff(int index)
	{
		if (index >= PrepareSelectBuff.Count)
		{
			return null;
		}
		return PrepareSelectBuff[index];
	}

	public BossRushBuffInfo? GetIndexPrepareSelectScoreBuff(int index)
	{
		if (index >= PrepareSelectScoreBuff.Count)
		{
			return null;
		}
		return PrepareSelectScoreBuff[index];
	}

	public void SetPrepareSelectBuff(BossRushBuffInfo[] buff)
	{
		PrepareSelectBuff = new List<BossRushBuffInfo>();
		foreach (BossRushBuffInfo item in buff)
		{
			PrepareSelectBuff.Add(item);
		}
	}

	public void SetPrepareSelectScoreBuff(BossRushBuffInfo[] buff)
	{
		PrepareSelectScoreBuff = new List<BossRushBuffInfo>();
		foreach (BossRushBuffInfo item in buff)
		{
			PrepareSelectScoreBuff.Add(item);
		}
	}

	public int GetBuffMaxCount()
	{
		return CurrentSelectBuff.Count;
	}

	public void SetIndexTeamMembers(int index, int roleId)
	{
		if (CurrentTeamMembers.Count <= index)
		{
			while (CurrentTeamMembers.Count < index)
			{
				CurrentTeamMembers.Add(0);
			}
			CurrentTeamMembers.Add(roleId);
		}
		else
		{
			CurrentTeamMembers[index] = roleId;
		}
	}

	public void ReSortTeamMembers()
	{
		List<int> list = new List<int>();
		foreach (int currentTeamMember in CurrentTeamMembers)
		{
			if (currentTeamMember > 0)
			{
				list.Add(currentTeamMember);
			}
		}
		while (list.Count < CurrentTeamMembers.Count)
		{
			list.Add(0);
		}
		CurrentTeamMembers = list;
	}

	public void SetCurrentTeamMembers(int[] members)
	{
		CurrentTeamMembers = new List<int>(members);
	}

	public int GetRecommendLevel()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (LevelInfo == null || !LevelInfo.GetConfig().HasValue)
		{
			return 0;
		}
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		BossRushActivity value = LevelInfo.GetConfig().Value;
		return instance.GetRecommendLevel(value.InstId, WorldLevelModel.Instance.CurWorldLevel);
	}

	public bool GetIfLevelTooLow()
	{
		int num = 0;
		int num2 = 0;
		foreach (int currentTeamMember in CurrentTeamMembers)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(currentTeamMember);
			if (roleInstanceById != null)
			{
				num += roleInstanceById.GetLevelData().GetLevel();
				num2++;
			}
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(currentTeamMember);
			if (roleDataById != null)
			{
				num += roleDataById.GetLevelData().GetLevel();
				num2++;
			}
		}
		if (num2 == 0)
		{
			return true;
		}
		if ((float)num / (float)num2 < (float)GetRecommendLevel())
		{
			return true;
		}
		return false;
	}

	public void Clear()
	{
		CurrentSelectBuff = new List<BossRushBuffInfo>();
		CurrentTeamMembers = new List<int>();
	}

	public void ClearTeamInfo()
	{
		CurrentTeamMembers = new List<int>();
	}
}
