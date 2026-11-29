using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;
using CSharpScript.Game.Module.RoleUi;

public class BossRushLevelDetailInfo
{
	private int ActivityId;

	private int Id;

	private int Score;

	private double UnLockTime;

	private List<BossRushBuffInfo> BuffInfo = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> UnlockBuffInfo = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> OptionBuffInfo = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> ScoreBuffInfo = new List<BossRushBuffInfo>();

	private List<BossRushBuffInfo> AllScoreBuffInfo = new List<BossRushBuffInfo>();

	private List<BossRushRoleInfo> RoleInfo = new List<BossRushRoleInfo>();

	private bool IsOpen;

	public void Phrase(int activityId, BossRushLevelData data, int[] unlockBuffs)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = activityId;
		SetId(data.InstId);
		SetScore(data.Score);
		SetUnLockTime((double)data.StartTime / 1000.0);
		IsOpen = data.IsOpen;
		BuffInfo = new List<BossRushBuffInfo>();
		UnlockBuffInfo = new List<BossRushBuffInfo>();
		OptionBuffInfo = new List<BossRushBuffInfo>();
		ScoreBuffInfo = new List<BossRushBuffInfo>();
		AllScoreBuffInfo = new List<BossRushBuffInfo>();
		foreach (BuffSelection item in data.BuffSelectionRecord)
		{
			BossRushBuffInfo bossRushBuffInfo = new BossRushBuffInfo();
			bossRushBuffInfo.BuffId = item.BuffId;
			bossRushBuffInfo.Slot = item.Slot;
			bossRushBuffInfo.ChangeAble = (int)item.BuffSelectionStatus != 2 && (int)item.BuffSelectionStatus != 3;
			bossRushBuffInfo.State = item.BuffSelectionStatus;
			BuffInfo.Add(bossRushBuffInfo);
		}
		BossRushActivity value = GetConfig().Value;
		int[] array = value.OptionalBuff();
		foreach (int buffId in array)
		{
			BossRushBuffInfo bossRushBuffInfo2 = new BossRushBuffInfo();
			bossRushBuffInfo2.BuffId = buffId;
			bossRushBuffInfo2.Slot = -1;
			bossRushBuffInfo2.ChangeAble = true;
			OptionBuffInfo.Add(bossRushBuffInfo2);
		}
		array = unlockBuffs;
		foreach (int buffId2 in array)
		{
			BossRushBuffInfo bossRushBuffInfo3 = new BossRushBuffInfo();
			bossRushBuffInfo3.BuffId = buffId2;
			bossRushBuffInfo3.Slot = -1;
			bossRushBuffInfo3.ChangeAble = true;
			UnlockBuffInfo.Add(bossRushBuffInfo3);
		}
		int num = 1;
		foreach (int item2 in data.ScoreBuff)
		{
			BossRushBuffInfo bossRushBuffInfo4 = new BossRushBuffInfo();
			bossRushBuffInfo4.BuffId = item2;
			bossRushBuffInfo4.Slot = num++;
			bossRushBuffInfo4.ChangeAble = true;
			bossRushBuffInfo4.State = (BossRushBuffSelectionStatus)1;
			ScoreBuffInfo.Add(bossRushBuffInfo4);
		}
		for (int j = num; j <= 2; j++)
		{
			BossRushBuffInfo bossRushBuffInfo5 = new BossRushBuffInfo();
			bossRushBuffInfo5.BuffId = 0;
			bossRushBuffInfo5.Slot = num++;
			value = GetConfig().Value;
			bossRushBuffInfo5.ChangeAble = value.ScoreBuffCount >= j;
			value = GetConfig().Value;
			bossRushBuffInfo5.State = (BossRushBuffSelectionStatus)((value.ScoreBuffCount < j) ? 3 : 0);
			ScoreBuffInfo.Add(bossRushBuffInfo5);
		}
		value = GetConfig().Value;
		array = value.ScoreBuff();
		foreach (int buffId3 in array)
		{
			BossRushBuffInfo bossRushBuffInfo6 = new BossRushBuffInfo();
			bossRushBuffInfo6.BuffId = buffId3;
			bossRushBuffInfo6.Slot = -1;
			bossRushBuffInfo6.ChangeAble = true;
			AllScoreBuffInfo.Add(bossRushBuffInfo6);
		}
		RoleInfo = new List<BossRushRoleInfo>();
		int num2 = 0;
		foreach (int item3 in data.CharacterSelectionRecord)
		{
			BossRushRoleInfo bossRushRoleInfo = new BossRushRoleInfo();
			bossRushRoleInfo.RoleId = item3;
			bossRushRoleInfo.Slot = num2;
			num2++;
			RoleInfo.Add(bossRushRoleInfo);
		}
	}

	public void SetId(int id)
	{
		Id = id;
	}

	public void SetScore(int score)
	{
		Score = score;
	}

	public void SetUnLockTime(double unLockTime)
	{
		UnLockTime = unLockTime;
	}

	public int GetId()
	{
		return Id;
	}

	public string GetMonsterTexturePath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		return value.PreviewTexture;
	}

	public string GetBigMonsterTexturePath()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		return value.StageTexture;
	}

	public string GetMonsterName()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		int bossInfo = value.BossInfo;
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(bossInfo);
		if (!monsterInfoConfig.HasValue)
		{
			return "";
		}
		MonsterInfo value2 = monsterInfoConfig.Value;
		return value2.Name;
	}

	public string GetLevelDesc()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		return value.LevelDesc;
	}

	public int[] GetRecommendElementIdArray()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = GetInstanceDungeonConfig().Value;
		return NoLinq.ToArray<int>((IEnumerable<int>)value.RecommendElement());
	}

	public bool GetUnLockState()
	{
		return IsOpen;
	}

	public int GetScore()
	{
		return Score;
	}

	public string GetUnlockTimeText()
	{
		if (TimeUtil.Instance.GetServerTime() < UnLockTime)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(UnLockTime - TimeUtil.Instance.GetServerTime());
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew("BossRushUnLockTime", (string)null);
			if (localTextNew == null)
			{
				return "";
			}
			return StringUtils.Format(localTextNew, new string[1] { remainTimeDataFormat.CountDownText ?? "" });
		}
		return ConfigMultiTextLang.GetLocalTextNew("BossRushUnlockCondition", (string)null) ?? "";
	}

	public double GetUnLockTime()
	{
		return UnLockTime;
	}

	public Nullable GetConfig()
	{
		return BossRushConfig.Instance.GetBossRushByActivityIdAndInstanceId(ActivityId, Id);
	}

	public int GetMaxBuffCount()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value;
		if (BossRushModel.Instance.CurrentSelectBuffTabName != EBuffTabName.Normal)
		{
			value = GetConfig().Value;
			return value.ScoreBuffCount;
		}
		value = GetConfig().Value;
		return value.BuffCount;
	}

	public int GetInstanceDungeonId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		return value.InstId;
	}

	public int GetInstanceDungeonFormationId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = GetInstanceDungeonConfig().Value;
		return value.FightFormationId;
	}

	public int GetInstanceDungeonFormationNumb()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(GetInstanceDungeonFormationId());
		if (!fightFormationConfig.HasValue)
		{
			return 0;
		}
		FightFormation value = fightFormationConfig.Value;
		return value.LimitCount().Length;
	}

	public Nullable GetInstanceDungeonConfig()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BossRushActivity value = GetConfig().Value;
		int instId = value.InstId;
		return InstanceDungeonConfig.Instance.GetConfig(instId);
	}

	public BossRushTeamInfo ConvertToTeamInfo()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		BossRushTeamInfo bossRushTeamInfo = new BossRushTeamInfo();
		bossRushTeamInfo.SetCurrentSelectLevel(this);
		List<int> list = new List<int>();
		foreach (BossRushRoleInfo item in RoleInfo)
		{
			int roleId = item.RoleId;
			if (roleId >= 100000)
			{
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(roleId);
				if (trialRoleConfig.HasValue)
				{
					RoleConfig instance = RoleConfig.Instance;
					TrialRoleInfo value = trialRoleConfig.Value;
					Nullable trialRoleConfigByGroupId = instance.GetTrialRoleConfigByGroupId(value.GroupId);
					if (trialRoleConfigByGroupId.HasValue)
					{
						value = trialRoleConfigByGroupId.Value;
						list.Add(value.Id);
					}
				}
			}
			else
			{
				list.Add(roleId);
			}
		}
		bossRushTeamInfo.SetCurrentTeamMembers(list.ToArray());
		bossRushTeamInfo.LevelInfo = this;
		bossRushTeamInfo.InitLevelBuff(BuffInfo.ToArray(), UnlockBuffInfo.ToArray(), OptionBuffInfo.ToArray(), ScoreBuffInfo.ToArray(), AllScoreBuffInfo.ToArray());
		bossRushTeamInfo.InitPrepareSelectBuff();
		bossRushTeamInfo.InitPrepareSelectScoreBuff();
		bossRushTeamInfo.ActivityId = ActivityId;
		return bossRushTeamInfo;
	}
}
