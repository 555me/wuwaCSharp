using System.Collections.Generic;
using Aki.Config;

public class MowingTowerTeamInfo
{
	public int ActivityId;

	private MowingTowerLevelDetailInfo? CurrentSelectLevelDetailInfo;

	private List<MowingTowerBuffInfo> CurrentSelectBuff = new List<MowingTowerBuffInfo>();

	private readonly List<MowingTowerBuffInfo> CurrentOptionBuff = new List<MowingTowerBuffInfo>();

	private List<MowingTowerBuffInfo> PrepareSelectBuff = new List<MowingTowerBuffInfo>();

	private List<int> CurrentTeamFirstMembers = new List<int>();

	private List<int> CurrentTeamLowMembers = new List<int>();

	public MowingTowerLevelDetailInfo? LevelInfo;

	public MowingTowerLevelDetailInfo? GetCurrentSelectLevel()
	{
		return CurrentSelectLevelDetailInfo;
	}

	public List<MowingTowerBuffInfo> GetCurrentSelectBuff()
	{
		return CurrentSelectBuff;
	}

	public List<MowingTowerBuffInfo> GetPrepareSelectBuff()
	{
		return PrepareSelectBuff;
	}

	public (List<int>, List<int>) GetCurrentTeamMembers()
	{
		return (CurrentTeamFirstMembers, CurrentTeamLowMembers);
	}

	public void SetCurrentSelectLevel(MowingTowerLevelDetailInfo info)
	{
		CurrentSelectLevelDetailInfo = info;
	}

	public void InitLevelBuff(MowingTowerBuffInfo[] buff, MowingTowerBuffInfo[] unlockBuffs)
	{
		CurrentSelectBuff = new List<MowingTowerBuffInfo>();
		MowingTowerBuffInfo[] array = buff;
		foreach (MowingTowerBuffInfo mowingTowerBuffInfo in array)
		{
			MowingTowerBuffInfo mowingTowerBuffInfo2 = new MowingTowerBuffInfo();
			mowingTowerBuffInfo2.BuffId = mowingTowerBuffInfo.BuffId;
			mowingTowerBuffInfo2.Slot = mowingTowerBuffInfo.Slot;
			mowingTowerBuffInfo2.ChangeAble = mowingTowerBuffInfo.ChangeAble;
			CurrentSelectBuff.Add(mowingTowerBuffInfo2);
		}
		array = buff;
		foreach (MowingTowerBuffInfo mowingTowerBuffInfo3 in array)
		{
			if (mowingTowerBuffInfo3.BuffId > 0)
			{
				CurrentOptionBuff.Add(mowingTowerBuffInfo3);
			}
		}
		array = unlockBuffs;
		foreach (MowingTowerBuffInfo mowingTowerBuffInfo4 in array)
		{
			if (mowingTowerBuffInfo4.BuffId > 0)
			{
				CurrentOptionBuff.Add(mowingTowerBuffInfo4);
			}
		}
	}

	public MowingTowerBuffInfo? GetIndexBuff(int index)
	{
		if (index >= CurrentSelectBuff.Count)
		{
			return null;
		}
		return CurrentSelectBuff[index];
	}

	public List<MowingTowerBuffInfo> GetOptionBuff()
	{
		List<MowingTowerBuffInfo> list = new List<MowingTowerBuffInfo>();
		foreach (MowingTowerBuffInfo item in CurrentOptionBuff)
		{
			if ((item.BuffId > 0 || item.Slot < 0) && list.FindIndex((MowingTowerBuffInfo x) => x.BuffId == item.BuffId) == -1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void InitPrepareSelectBuff()
	{
		PrepareSelectBuff = new List<MowingTowerBuffInfo>();
		foreach (MowingTowerBuffInfo item in CurrentSelectBuff)
		{
			PrepareSelectBuff.Add(item);
		}
	}

	public void SetIndexPrepareSelectBuff(int index, MowingTowerBuffInfo buff)
	{
		PrepareSelectBuff[index] = buff;
	}

	public MowingTowerBuffInfo? GetIndexPrepareSelectBuff(int index)
	{
		return PrepareSelectBuff[index];
	}

	public void SetPrepareSelectBuff(MowingTowerBuffInfo[] buff)
	{
		PrepareSelectBuff = new List<MowingTowerBuffInfo>();
		foreach (MowingTowerBuffInfo item in buff)
		{
			PrepareSelectBuff.Add(item);
		}
	}

	public int GetBuffMaxCount()
	{
		return CurrentSelectBuff.Count;
	}

	public void SetIndexTeamMembers(ETeamBelong belong, int index, int roleId)
	{
		switch (belong)
		{
		case ETeamBelong.FirstPart:
			SetIndexFirstTeamMembers(index, roleId);
			break;
		case ETeamBelong.LowPart:
			SetIndexLowTeamMembers(index, roleId);
			break;
		}
	}

	public void SetIndexFirstTeamMembers(int index, int roleId)
	{
		if (CurrentTeamFirstMembers.Count <= index)
		{
			CurrentTeamFirstMembers.Add(roleId);
		}
		else
		{
			CurrentTeamFirstMembers[index] = roleId;
		}
	}

	public void SetIndexLowTeamMembers(int index, int roleId)
	{
		if (CurrentTeamLowMembers.Count <= index)
		{
			CurrentTeamLowMembers.Add(roleId);
		}
		else
		{
			CurrentTeamLowMembers[index] = roleId;
		}
	}

	public void ReSortTeamMembers(ETeamBelong belong)
	{
		switch (belong)
		{
		case ETeamBelong.FirstPart:
			ReSortFirstTeamMembers();
			break;
		case ETeamBelong.LowPart:
			ReSortLowTeamMembers();
			break;
		}
	}

	public void ReSortFirstTeamMembers()
	{
		List<int> list = new List<int>();
		foreach (int currentTeamFirstMember in CurrentTeamFirstMembers)
		{
			if (currentTeamFirstMember > 0)
			{
				list.Add(currentTeamFirstMember);
			}
		}
		for (int i = list.Count; i < CurrentTeamFirstMembers.Count; i++)
		{
			list.Add(0);
		}
		CurrentTeamFirstMembers = list;
	}

	public void ReSortLowTeamMembers()
	{
		List<int> list = new List<int>();
		foreach (int currentTeamLowMember in CurrentTeamLowMembers)
		{
			if (currentTeamLowMember > 0)
			{
				list.Add(currentTeamLowMember);
			}
		}
		for (int i = list.Count; i < CurrentTeamLowMembers.Count; i++)
		{
			list.Add(0);
		}
		CurrentTeamLowMembers = list;
	}

	public void SetCurrentTeamMembers(int[] firstPartRole, int[] lowPartRole)
	{
		CurrentTeamFirstMembers = new List<int>(firstPartRole);
		CurrentTeamLowMembers = new List<int>(lowPartRole);
	}

	public int GetRecommendLevel()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		MowTowerLevelsRe value = LevelInfo.GetConfig().Value;
		return instance.GetRecommendLevel(value.InstIds()[0], WorldLevelModel.Instance.CurWorldLevel);
	}

	public bool GetIfLevelTooLow()
	{
		float num = 0f;
		int num2 = 0;
		foreach (int currentTeamFirstMember in CurrentTeamFirstMembers)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(currentTeamFirstMember);
			if (roleInstanceById != null)
			{
				num += (float)roleInstanceById.GetLevelData().GetLevel();
				num2++;
			}
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(currentTeamFirstMember);
			if (roleDataById != null)
			{
				num += (float)roleDataById.GetLevelData().GetLevel();
				num2++;
			}
		}
		float num3 = ((num2 > 0) ? (num / (float)num2) : 0f);
		if (num3 < (float)GetRecommendLevel() && num3 != 0f)
		{
			return true;
		}
		foreach (int currentTeamLowMember in CurrentTeamLowMembers)
		{
			RoleInstance roleInstanceById2 = RoleModel.Instance.GetRoleInstanceById(currentTeamLowMember);
			if (roleInstanceById2 != null)
			{
				num += (float)roleInstanceById2.GetLevelData().GetLevel();
				num2++;
			}
			RoleDataBase roleDataById2 = RoleModel.Instance.GetRoleDataById(currentTeamLowMember);
			if (roleDataById2 != null)
			{
				num += (float)roleDataById2.GetLevelData().GetLevel();
				num2++;
			}
		}
		float num4 = ((num2 > 0) ? (num / (float)num2) : 0f);
		if (num4 < (float)GetRecommendLevel() && num4 != 0f)
		{
			return true;
		}
		return false;
	}

	public void Clear()
	{
		CurrentSelectBuff = new List<MowingTowerBuffInfo>();
		CurrentTeamFirstMembers = new List<int>();
		CurrentTeamLowMembers = new List<int>();
	}
}
