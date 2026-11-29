using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Ui;

[Config(0)]
public class InstanceDungeonConfig : ConfigBase
{
	private readonly Dictionary<string, EUiViewName[]> LimitViewNameMapping = new Dictionary<string, EUiViewName[]>
	{
		["EditFormationView"] = new EUiViewName[2]
		{
			EUiViewName.Formation2DView,
			EUiViewName.Formation3DView
		},
		["EditBattleTeamView"] = new EUiViewName[1] { EUiViewName.BattleTeam2DView }
	};

	private readonly Dictionary<int, TWorldLevelToRecommendLevel[]> RecommendLevelLookupMap = new Dictionary<int, TWorldLevelToRecommendLevel[]>();

	private readonly Dictionary<EUiViewName, Func<bool>> LimitViewCheckMap = new Dictionary<EUiViewName, Func<bool>>();

	private static InstanceDungeonConfig? _Instance;

	public static InstanceDungeonConfig Instance => _Instance;

	protected override bool OnInit()
	{
		LimitViewCheckMap[EUiViewName.RoleRootView] = CheckLimitRoleRootView;
		LimitViewCheckMap[EUiViewName.WeaponRootView] = CheckLimitWeaponRootView;
		return true;
	}

	private TWorldLevelToRecommendLevel[]? TryGetRecommendLevelLookupList(int id)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!RecommendLevelLookupMap.TryGetValue(id, out TWorldLevelToRecommendLevel[] value))
		{
			Nullable config = GetConfig(id);
			if (config.HasValue)
			{
				InstanceDungeon value2 = config.Value;
				int recommendLevelLength = value2.RecommendLevelLength;
				value = new TWorldLevelToRecommendLevel[recommendLevelLength];
				for (int i = 0; i < recommendLevelLength; i++)
				{
					value2 = config.Value;
					Nullable val = value2.RecommendLevel(i);
					if (val.HasValue)
					{
						TWorldLevelToRecommendLevel[] array = value;
						int num = i;
						DicIntInt value3 = val.Value;
						int key = value3.Key;
						value3 = val.Value;
						array[num] = new TWorldLevelToRecommendLevel(key, value3.Value);
					}
				}
				Array.Sort(value, (TWorldLevelToRecommendLevel a, TWorldLevelToRecommendLevel b) => a.Item1 - b.Item1);
				RecommendLevelLookupMap[id] = value;
			}
		}
		return value;
	}

	public Nullable GetConfig(int id)
	{
		Nullable config = ConfigInstanceDungeonById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetCountConfig(int id)
	{
		Nullable config = ConfigInstanceEnterControlById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetTitleConfig(int id)
	{
		Nullable config = ConfigInstanceDungeonTitleById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取副本标题配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetTrialRoleConfig(int id)
	{
		Nullable config = ConfigInstanceTrialRoleConfigById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)49, "获取副本试用角色配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetGameplayModeConfig(int id)
	{
		Nullable config = ConfigInstanceGameplayModeById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)49, "获取副本玩法模式配置错误", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public int GetLimitChallengeTimes(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable countConfig = GetCountConfig(id);
		if (!countConfig.HasValue)
		{
			return 0;
		}
		InstanceEnterControl valueOrDefault = countConfig.GetValueOrDefault();
		return valueOrDefault.EnterCount;
	}

	public bool CheckViewShield(int id, EUiViewName viewName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue)
		{
			return false;
		}
		InstanceDungeon value = config.Value;
		if (value.LimitViewNameLength == 0)
		{
			return false;
		}
		bool flag = false;
		value = config.Value;
		foreach (string item in value.LimitViewNameIter())
		{
			if (item == viewName.ToString() || (LimitViewNameMapping.TryGetValue(item, out EUiViewName[] value2) && Array.IndexOf(value2, viewName) >= 0))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (LimitViewCheckMap.TryGetValue(viewName, out Func<bool> value3))
		{
			return value3();
		}
		return true;
	}

	private bool CheckLimitRoleRootView()
	{
		if (TowerModel.Instance.CheckInTower())
		{
			return !TeamRoleSelectIsOpen();
		}
		if (ShipTowerModel.Instance.CheckInBattleShipTower())
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.ShipTowerDescView);
		}
		if (BabelTowerModel.Instance.CheckInBattleBabelTower())
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.BabelTowerHardLevelInfoViewNew);
		}
		if (LordGymController.Instance.IsInLordGymDungeon())
		{
			return !TeamRoleSelectIsOpen();
		}
		if (WheelTowerModel.Instance.CheckInInstanceDungeon())
		{
			return !UiManager.Instance.IsViewOpen(EUiViewName.WheelTowerTeamSelectView);
		}
		if (BossPilingModel.Instance.CheckIsBossPiling())
		{
			return !TeamRoleSelectIsOpen();
		}
		if (AdamSmasherController.Instance.IsInAdamSmasherDungeon())
		{
			return !TeamRoleSelectIsOpen();
		}
		return true;
	}

	private bool CheckLimitWeaponRootView()
	{
		return CheckLimitRoleRootView();
	}

	private bool TeamRoleSelectIsOpen()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.TeamRoleSelectView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.MultiTeamRoleSelectView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.AdamSmasherFormationView))
		{
			return true;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.TowerChallengeFormationView))
		{
			return true;
		}
		return false;
	}

	public int[]? GetUnlockCondition(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.GetEnterConditionArray();
	}

	public string GetUnlockConditionGroupHintText(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.EnterConditionText;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public int GetRecommendLevel(int id, int worldLevel)
	{
		TWorldLevelToRecommendLevel[] array = TryGetRecommendLevelLookupList(id);
		if (array == null)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "推荐等级区间配置错误", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		int num = 0;
		TWorldLevelToRecommendLevel[] array2 = array;
		foreach (TWorldLevelToRecommendLevel tWorldLevelToRecommendLevel in array2)
		{
			if (num == 0)
			{
				num = tWorldLevelToRecommendLevel.Item2;
			}
			else if (worldLevel >= tWorldLevelToRecommendLevel.Item1)
			{
				num = tWorldLevelToRecommendLevel.Item2;
			}
		}
		return num;
	}

	public int? GetInstanceRewardId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.RewardId;
	}

	public int? GetInstanceFirstRewardId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.FirstRewardId;
	}

	public bool IsMiniMapShow(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.MiniMapId;
		}
		return num != 0;
	}

	public (int, int) GetGuide(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		int item;
		InstanceDungeon valueOrDefault;
		if (!config.HasValue)
		{
			item = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			item = valueOrDefault.GuideType;
		}
		int item2;
		if (!config.HasValue)
		{
			item2 = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			item2 = valueOrDefault.GuideValue;
		}
		return (item, item2);
	}

	public Nullable GetTowerDefenseInstanceByInstance(int id)
	{
		return ConfigTowerDefenceInstanceByInstanceId.GetConfig(id, true);
	}

	public Nullable GetTowerDefenseConfigByActivityId(int id)
	{
		return ConfigTowerDefenseConfigById.GetConfig(id, true);
	}

	public Nullable GetTowerDefenseSettleById(int id)
	{
		return ConfigTowerDefenseSettleById.GetConfig(id, true);
	}

	public Nullable GetTowerDefenseConfigById(int id)
	{
		return ConfigTowerDefenceInstanceById.GetConfig(id, true);
	}

	public int GetTowerDefenseRankListSize()
	{
		return ConfigCommonParamById.GetIntConfig("TowerDefenceRankListSize").Value;
	}

	public Nullable GetTowerDefensePhantomById(int id)
	{
		return ConfigTowerDefencePhantomById.GetConfig(id, true);
	}

	public int? GetInstanceMapConfigId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig(id);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.MapConfigId;
	}

	public static InstanceDungeonConfig GetOrCreateInstance()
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
		_Instance = new InstanceDungeonConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
