using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class MowingTowerLevelDetailInfo
{
	private int ActivityId;

	private int Id;

	private int FirstPartScore;

	private int LowPartScore;

	private double UnLockTime;

	private List<MowingTowerBuffInfo> BuffInfo = new List<MowingTowerBuffInfo>();

	private List<MowingTowerBuffInfo> OptionBuffInfo = new List<MowingTowerBuffInfo>();

	private List<MowingTowerRoleInfo> FirstPartRoleInfo = new List<MowingTowerRoleInfo>();

	private List<MowingTowerRoleInfo> LowPartRoleInfo = new List<MowingTowerRoleInfo>();

	private bool IsOpen;

	public void Phrase(int activityId, MowTowerLevelsInfo data)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = activityId;
		SetId(data.LevelsId);
		SetFirstScore(data.FirstScore);
		SetLowerScore(data.SecondScore);
		SetUnLockTime((double)data.UnlockTime / 1000.0);
		IsOpen = data.IsUnlock;
		BuffInfo = new List<MowingTowerBuffInfo>();
		OptionBuffInfo = new List<MowingTowerBuffInfo>();
		if (data.BuffSelection.Count == 0)
		{
			MowingTowerBuffInfo mowingTowerBuffInfo = new MowingTowerBuffInfo();
			mowingTowerBuffInfo.BuffId = 0;
			mowingTowerBuffInfo.Slot = 1;
			mowingTowerBuffInfo.ChangeAble = true;
			BuffInfo.Add(mowingTowerBuffInfo);
		}
		else
		{
			foreach (int item in data.BuffSelection)
			{
				MowingTowerBuffInfo mowingTowerBuffInfo2 = new MowingTowerBuffInfo();
				mowingTowerBuffInfo2.BuffId = item;
				mowingTowerBuffInfo2.Slot = 1;
				mowingTowerBuffInfo2.ChangeAble = true;
				BuffInfo.Add(mowingTowerBuffInfo2);
			}
		}
		MowTowerLevelsRe value = GetConfig().Value;
		int[] array = value.OptionalBuff();
		foreach (int buffId in array)
		{
			MowingTowerBuffInfo mowingTowerBuffInfo3 = new MowingTowerBuffInfo();
			mowingTowerBuffInfo3.BuffId = buffId;
			mowingTowerBuffInfo3.Slot = 1;
			mowingTowerBuffInfo3.ChangeAble = true;
			OptionBuffInfo.Add(mowingTowerBuffInfo3);
		}
		FirstPartRoleInfo = new List<MowingTowerRoleInfo>();
		int num = 0;
		foreach (int item2 in data.FirstRoleSelection)
		{
			MowingTowerRoleInfo mowingTowerRoleInfo = new MowingTowerRoleInfo();
			mowingTowerRoleInfo.RoleId = item2;
			mowingTowerRoleInfo.Slot = num;
			num++;
			FirstPartRoleInfo.Add(mowingTowerRoleInfo);
		}
		LowPartRoleInfo = new List<MowingTowerRoleInfo>();
		foreach (int item3 in data.SecondRoleSelection)
		{
			MowingTowerRoleInfo mowingTowerRoleInfo2 = new MowingTowerRoleInfo();
			mowingTowerRoleInfo2.RoleId = item3;
			mowingTowerRoleInfo2.Slot = num;
			num++;
			LowPartRoleInfo.Add(mowingTowerRoleInfo2);
		}
	}

	public void SetId(int id)
	{
		Id = id;
	}

	public void SetFirstScore(int score)
	{
		FirstPartScore = score;
	}

	public void SetLowerScore(int score)
	{
		LowPartScore = score;
	}

	public void SetUnLockTime(double unLockTime)
	{
		UnLockTime = unLockTime;
	}

	public int GetId()
	{
		return Id;
	}

	public string GetNormalTexturePath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.NormalTexture;
	}

	public string GetLockTexturePath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.LockTexture;
	}

	public int[] GetRecommendElementIdArray(ETeamBelong belongTo)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = GetInstanceDungeonConfig(belongTo).Value;
		return value.RecommendElement();
	}

	public bool GetUnLockState()
	{
		return IsOpen;
	}

	public int GetScore()
	{
		return FirstPartScore + LowPartScore;
	}

	public int GetFirstScore()
	{
		return FirstPartScore;
	}

	public int GetLowScore()
	{
		return LowPartScore;
	}

	public string GetLevelTips()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.LevelTips;
	}

	public string GetUnlockTimeText()
	{
		if (TimeUtil.Instance.GetServerTime() < UnLockTime)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(UnLockTime - TimeUtil.Instance.GetServerTime());
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MowingTowerUnLockTime", (string)null), new string[1] { remainTimeDataFormat.CountDownText });
		}
		return ConfigMultiTextLang.GetLocalTextNew("MowingTowerUnlockCondition", (string)null);
	}

	public double GetUnLockTime()
	{
		return UnLockTime;
	}

	public Nullable GetConfig()
	{
		return MowingTowerConfig.Instance.GetBossMowingTowerConfigById(Id);
	}

	public int GetMaxBuffCount()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.BuffCount;
	}

	public int GetInstanceDungeonId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.InstIds()[0];
	}

	public bool GetIsInfinite()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.IsInfinite;
	}

	public string GetLevelDesc()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		return value.LevelDesc;
	}

	public Nullable GetInstanceDungeonConfig(ETeamBelong belongTo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		MowTowerLevelsRe value = GetConfig().Value;
		int id = value.InstIds()[(int)belongTo];
		return InstanceDungeonConfig.Instance.GetConfig(id);
	}

	public MowingTowerTeamInfo ConvertToTeamInfo()
	{
		MowingTowerTeamInfo mowingTowerTeamInfo = new MowingTowerTeamInfo();
		mowingTowerTeamInfo.SetCurrentSelectLevel(this);
		List<int> list = new List<int>();
		foreach (MowingTowerRoleInfo item in FirstPartRoleInfo)
		{
			list.Add(item.RoleId);
		}
		List<int> list2 = new List<int>();
		foreach (MowingTowerRoleInfo item2 in LowPartRoleInfo)
		{
			list2.Add(item2.RoleId);
		}
		mowingTowerTeamInfo.SetCurrentTeamMembers(list.ToArray(), list2.ToArray());
		mowingTowerTeamInfo.LevelInfo = this;
		mowingTowerTeamInfo.InitLevelBuff(BuffInfo.ToArray(), OptionBuffInfo.ToArray());
		mowingTowerTeamInfo.InitPrepareSelectBuff();
		mowingTowerTeamInfo.ActivityId = ActivityId;
		return mowingTowerTeamInfo;
	}
}
