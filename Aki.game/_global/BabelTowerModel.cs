using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class BabelTowerModel : ModelBase
{
	private BabelTowerInstanceData? CurrentChallengeInstDataInternal;

	public int ItemCountMax;

	public int CurrentQuickIndex = -1;

	public Dictionary<int, IBabelTowerSelectInfo> DeTermSelectInfo = new Dictionary<int, IBabelTowerSelectInfo>();

	public bool IsShowLeftTeamPanel;

	public int DeTermSelectIndex;

	public HashSet<int> ClearedDeTerms = new HashSet<int>();

	public int LevelChoseHandle;

	public int CurrentSelectLevel;

	private readonly List<IBabelTowerTeamTab> TeamTabList = new List<IBabelTowerTeamTab>();

	private static BabelTowerModel? _Instance;

	public BabelTowerInstanceData? CurrentChallengeInstData => CurrentChallengeInstDataInternal;

	public static BabelTowerModel Instance => _Instance;

	public void SetTraceId(string traceId)
	{
		if (CurrentChallengeInstDataInternal != null)
		{
			CurrentChallengeInstDataInternal.TraceId = traceId;
		}
	}

	protected override bool OnInit()
	{
		ItemCountMax = ConfigCommonParamById.GetIntConfig("BabelTowerItemCountMax").GetValueOrDefault();
		return true;
	}

	public void UpdateCurrentChallengeInstDataByNotify(BabelActivityInstInfoNotify notify)
	{
		if (CurrentChallengeInstDataInternal == null)
		{
			CurrentChallengeInstDataInternal = new BabelTowerInstanceData();
		}
		int roleCD = notify.RoleCD;
		CurrentChallengeInstDataInternal.LevelId = notify.LevelId;
		CurrentChallengeInstDataInternal.CurStarNum = notify.CurStar;
		CurrentChallengeInstDataInternal.UseReviveCount = notify.UseReviveCount;
		CurrentChallengeInstDataInternal.RoleCd = roleCD;
		CurrentChallengeInstDataInternal.BuffSelection = ((notify.BuffSelection == null) ? null : new List<int>((IEnumerable<int>)notify.BuffSelection));
		CurrentChallengeInstDataInternal.DeTermIdList = ((notify.BabelDeTermId == null) ? null : new List<int>((IEnumerable<int>)notify.BabelDeTermId));
		if (roleCD > 0)
		{
			SceneTeamModel.Instance.UpdateChangeRoleCooldown(roleCD);
		}
		EventSystem.Instance.Emit(EEventName.OnBabelActivityInstInfoUpdate);
	}

	public bool GetIfLevelTooLow(int instanceId, int[] roleList)
	{
		int num = 0;
		int num2 = 0;
		foreach (int id in roleList)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(id);
			if (roleInstanceById != null)
			{
				num += roleInstanceById.GetLevelData().GetLevel();
				num2++;
			}
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(id);
			if (roleDataById != null)
			{
				num += roleDataById.GetLevelData().GetLevel();
				num2++;
			}
		}
		if (num2 <= 0)
		{
			return false;
		}
		double num3 = (double)num / (double)num2;
		if (num3 < (double)GetRecommendLevel(instanceId) && num3 != 0.0)
		{
			return true;
		}
		return false;
	}

	public int GetRecommendLevel(int instanceId)
	{
		return InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
	}

	public Nullable CalculateDifficultyConfigByStarNum(int activityId, int starNum)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BabelTowerDifficulty> configList = ConfigBabelTowerDifficultyByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return null;
		}
		for (int num = configList.Count - 1; num >= 0; num--)
		{
			BabelTowerDifficulty value = configList[num];
			if (starNum >= value.StarNum)
			{
				return value;
			}
		}
		return null;
	}

	public List<int> GetSelectedDeTermList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in DeTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && value.State == EBabelTowerDeTermState.Select)
			{
				list.Add(key);
			}
		}
		return list;
	}

	public List<int> GetAllActiveDeTermList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in DeTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && (value.State == EBabelTowerDeTermState.Select || value.State == EBabelTowerDeTermState.StaticSelect))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public int GetCurrentDeTermStar()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in DeTermSelectInfo)
		{
			int key = item.Key;
			IBabelTowerSelectInfo value = item.Value;
			if (key != 0 && (value.State == EBabelTowerDeTermState.Select || value.State == EBabelTowerDeTermState.StaticSelect))
			{
				BabelTowerDeTerm babelTowerDeTerm = BabelTowerConfig.Instance.GetBabelTowerDeTerm(key);
				num += babelTowerDeTerm.Star;
			}
		}
		return num;
	}

	public int GetSelectedDeTermCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, IBabelTowerSelectInfo> item in DeTermSelectInfo)
		{
			IBabelTowerSelectInfo value = item.Value;
			if (value.State == EBabelTowerDeTermState.Select || value.State == EBabelTowerDeTermState.StaticSelect)
			{
				num++;
			}
		}
		return num;
	}

	public IBabelTowerSelectInfo? GetDeTermSelectInfo(int deTermId)
	{
		return DeTermSelectInfo.GetValueOrDefault(deTermId);
	}

	public int CoverStarNumToQualityId(int starNum)
	{
		return starNum + 2;
	}

	public bool CheckInBattleBabelTower()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 30)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanRevive()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerInstanceData currentChallengeInstData = CurrentChallengeInstData;
		if (currentChallengeInstData == null)
		{
			return false;
		}
		Nullable config = ConfigBabelTowerLevelById.GetConfig(currentChallengeInstData.LevelId, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			BabelTowerLevel value = config.Value;
			num = value.ReviveStar;
		}
		int num2 = num;
		return currentChallengeInstData.CurStarNum >= num2;
	}

	public int GetCurStarNum()
	{
		return CurrentChallengeInstData?.CurStarNum ?? 0;
	}

	public List<FormationData> GetPresetTeamList()
	{
		List<FormationData> list = new List<FormationData>();
		for (int i = 1; i <= 10; i++)
		{
			FormationData formationData = FormationModel.Instance.GetFormationData(i);
			if (formationData == null)
			{
				formationData = new FormationData(i);
			}
			list.Add(formationData);
		}
		return list;
	}

	public List<IBabelTowerTeamTab> GetTeamTabList()
	{
		if (TeamTabList.Count > 0)
		{
			return TeamTabList;
		}
		TeamTabList.Add(new BabelTowerTeamTab
		{
			TabType = EBabelTowerTeamTabType.RoleList,
			Title = "GhostShipRoleList_Text"
		});
		TeamTabList.Add(new BabelTowerTeamTab
		{
			TabType = EBabelTowerTeamTabType.UseTeam,
			Title = "GhostShipPreTeam_Text"
		});
		return TeamTabList;
	}

	public static BabelTowerModel GetOrCreateInstance()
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
		_Instance = new BabelTowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BabelTowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
