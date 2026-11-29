using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

[Model(0)]
public class BossRushModel : ModelBase
{
	public BossRushLevelDetailInfo? CurrentSelectLevelDetailData;

	public BossRushTeamInfo? CurrentTeamInfo;

	public int CurrentChangeBuffSlot;

	public bool PlayBackAnimation;

	public List<int> CurrentOpenBossRushActivityIds = new List<int>();

	public int CurrentSelectActivityId;

	private readonly Dictionary<int, BossRushTeamInfo> TeamInfoMap = new Dictionary<int, BossRushTeamInfo>();

	private readonly Dictionary<int, List<int>> CurrentTakeRewardsMap = new Dictionary<int, List<int>>();

	public EBuffTabName CurrentSelectBuffTabName;

	public bool OnlyOpenRewardView;

	public List<int> ChoseBuffInGameHandleList = new List<int>();

	private static BossRushModel? _Instance;

	public static BossRushModel Instance => _Instance;

	public int GetFullScore(int activityId)
	{
		if (!(ActivityModel.Instance.GetActivityById(activityId) is BossRushData bossRushData))
		{
			return 0;
		}
		int num = 0;
		foreach (BossRushLevelDetailInfo item in bossRushData.GetBossRushLevelDetailInfo())
		{
			num += item.GetScore();
		}
		return num;
	}

	public BossRushTeamInfo GetBossRushTeamInfoByActivityId(int activityId)
	{
		if (!TeamInfoMap.TryGetValue(activityId, out BossRushTeamInfo value))
		{
			value = new BossRushTeamInfo();
			TeamInfoMap[activityId] = value;
		}
		return value;
	}

	public int[] GetHaveUnTakeRewardIds(int activityId)
	{
		List<int> list = new List<int>();
		int fullScore = GetFullScore(activityId);
		List<int> list2 = new List<int>();
		foreach (int item in list)
		{
			int num = 0;
			if (fullScore >= num && CurrentTakeRewardsMap.TryGetValue(activityId, out List<int> value) && !value.Contains(item))
			{
				list2.Add(item);
			}
		}
		return list2.ToArray();
	}

	public int[] GetLevelSelectRoleIds(BossRushTeamInfo data)
	{
		return data.GetCurrentTeamMembers();
	}

	public bool CheckInBossRush()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		if (value.InstSubType == 20)
		{
			return GameModeController.Instance.IsInInstance();
		}
		return false;
	}

	public static BossRushModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BossRushModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BossRushModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
