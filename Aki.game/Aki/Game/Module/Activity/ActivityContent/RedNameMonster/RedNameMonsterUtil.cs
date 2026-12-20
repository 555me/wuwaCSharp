using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Module.InstanceDungeon;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

public static class RedNameMonsterUtil
{
	public static ERedNameMonsterState RedNameMonsterState(int levelPlayId)
	{
		if (!IsLevelPlayPassed(levelPlayId))
		{
			return ERedNameMonsterState.Unchecked;
		}
		return ERedNameMonsterState.Checked;
	}

	public static bool IsLevelPlayPassed(int levelPlayId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayModel instance = LevelPlayModel.Instance;
		LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(levelPlayId);
		if ((levelPlayInfo != null && levelPlayInfo.IsFirstPass) || instance.InstShareLevelPlayFirstList.Contains(levelPlayId))
		{
			return true;
		}
		Nullable bossConfigByPlayId = RedNameMonsterConfig.Instance.GetBossConfigByPlayId(levelPlayId);
		if (bossConfigByPlayId.HasValue)
		{
			InstanceDungeonEntranceModel instance2 = InstanceDungeonEntranceModel.Instance;
			RedNameBoss value = bossConfigByPlayId.Value;
			return instance2.IsInstancePassed(value.InstanceId);
		}
		return false;
	}

	public static bool IsLevelKilledToday(int levelPlayId)
	{
		return ActivityRedNameMonsterController.Instance.IsCycleCompleted(levelPlayId);
	}

	public static bool ShouldRefreshMonster(int[] monsterIds, int monsterId)
	{
		if (monsterIds.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < monsterIds.Length; i++)
		{
			if (monsterIds[i] == monsterId)
			{
				return true;
			}
		}
		return false;
	}

	public static long GetLevelPlayRefreshTime(int levelPlayId)
	{
		return LevelPlayModel.Instance.GetLevelPlayInfo(levelPlayId)?.RefreshTime ?? 0;
	}

	public static double GetMonsterCdLeftTime(int monsterId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(monsterId);
		int levelPlayId;
		if (!val.HasValue)
		{
			levelPlayId = 0;
		}
		else
		{
			RedNameMonster valueOrDefault = val.GetValueOrDefault();
			levelPlayId = valueOrDefault.PlayId;
		}
		double num = (double)GetLevelPlayRefreshTime(levelPlayId) - TimeUtil.Instance.GetServerTime();
		if (!(num > 0.0))
		{
			return 0.0;
		}
		return num;
	}

	public static ERedNameMonsterViewState GetMonsterViewState(int monsterId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(monsterId);
		if (!val.HasValue)
		{
			return ERedNameMonsterViewState.None;
		}
		RedNameMonster value = val.Value;
		int playId = value.PlayId;
		ERedNameMonsterViewState eRedNameMonsterViewState = ERedNameMonsterViewState.None;
		if (RedNameMonsterState(playId) == ERedNameMonsterState.Checked)
		{
			eRedNameMonsterViewState |= ERedNameMonsterViewState.Checked;
		}
		if (IsLevelKilledToday(playId) && GetMonsterCdLeftTime(monsterId) > 0.0)
		{
			eRedNameMonsterViewState |= ERedNameMonsterViewState.InCd;
		}
		return eRedNameMonsterViewState;
	}

	public static (int Level, int NeedCount) GetBossLevelAndNeedCount(int bossId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameBoss> allBossConfig = RedNameMonsterConfig.Instance.GetAllBossConfig();
		for (int i = 0; i < allBossConfig.Count; i++)
		{
			RedNameBoss val = allBossConfig[i];
			if (val.Id == bossId)
			{
				int item = i + 1;
				val = allBossConfig[i];
				return (Level: item, NeedCount: val.NeedCount);
			}
		}
		return (Level: 0, NeedCount: 0);
	}

	public static int GetClearedPointCount()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameMonsterConfig.Instance.GetAllMonsterConfig();
		int num = 0;
		foreach (RedNameMonster item in allMonsterConfig)
		{
			RedNameMonster current = item;
			if (RedNameMonsterState(current.PlayId) == ERedNameMonsterState.Checked)
			{
				num++;
			}
		}
		return num;
	}

	public static EBossLockState GetBossLockState(int bossId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameBoss> allBossConfig = RedNameMonsterConfig.Instance.GetAllBossConfig();
		int num = -1;
		RedNameBoss val;
		for (int i = 0; i < allBossConfig.Count; i++)
		{
			val = allBossConfig[i];
			if (val.Id == bossId)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return EBossLockState.BattleCountNotEnough;
		}
		EBossLockState eBossLockState = EBossLockState.None;
		int clearedPointCount = GetClearedPointCount();
		val = allBossConfig[num];
		if (clearedPointCount < val.NeedCount)
		{
			eBossLockState |= EBossLockState.BattleCountNotEnough;
		}
		if (num > 0)
		{
			val = allBossConfig[num - 1];
			if (RedNameMonsterState(val.PlayId) != ERedNameMonsterState.Checked)
			{
				eBossLockState |= EBossLockState.PreviousStageNotCleared;
			}
		}
		return eBossLockState;
	}

	public static bool IsBossUnlocked(int bossId)
	{
		return GetBossLockState(bossId) == EBossLockState.None;
	}

	public static int GetCurrentBossId()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameBoss> allBossConfig = RedNameMonsterConfig.Instance.GetAllBossConfig();
		if (allBossConfig.Count == 0)
		{
			return 0;
		}
		int clearedPointCount = GetClearedPointCount();
		RedNameBoss val;
		for (int i = 0; i < allBossConfig.Count; i++)
		{
			val = allBossConfig[i];
			if (val.NeedCount >= clearedPointCount)
			{
				val = allBossConfig[i];
				return val.Id;
			}
		}
		val = allBossConfig[allBossConfig.Count - 1];
		return val.Id;
	}

	public static int GetLowestUncheckedBossId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameBoss item in RedNameMonsterConfig.Instance.GetAllBossConfig())
		{
			RedNameBoss current = item;
			if (RedNameMonsterState(current.PlayId) == ERedNameMonsterState.Unchecked)
			{
				return current.Id;
			}
		}
		return 0;
	}

	public static bool IsAllChecked()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameMonsterConfig.Instance.GetAllMonsterConfig();
		IReadOnlyList<RedNameBoss> allBossConfig = RedNameMonsterConfig.Instance.GetAllBossConfig();
		if (allMonsterConfig.Count == 0 || allBossConfig.Count == 0)
		{
			return false;
		}
		foreach (RedNameMonster item in allMonsterConfig)
		{
			RedNameMonster current = item;
			if (RedNameMonsterState(current.PlayId) != ERedNameMonsterState.Checked)
			{
				return false;
			}
		}
		foreach (RedNameBoss item2 in allBossConfig)
		{
			RedNameBoss current2 = item2;
			if (RedNameMonsterState(current2.PlayId) != ERedNameMonsterState.Checked)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsRedNameBossInstance(int instanceId)
	{
		return RedNameMonsterConfig.Instance.GetBossConfigByInstanceId(instanceId).HasValue;
	}

	public static int GetMonsterAreaOrder(int areaId, int monsterId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = 1;
		IReadOnlyList<RedNameMonster> allMonsterConfig = RedNameMonsterConfig.Instance.GetAllMonsterConfig();
		foreach (RedNameArea item in RedNameMonsterConfig.Instance.GetAllAreaConfig())
		{
			RedNameArea current = item;
			foreach (RedNameMonster item2 in allMonsterConfig)
			{
				RedNameMonster current2 = item2;
				if (current2.AreaId == current.Id && (current.Id != areaId || current2.Id < monsterId))
				{
					num++;
				}
			}
			if (current.Id == areaId)
			{
				break;
			}
		}
		return num;
	}

	public static int GetRecommendedMonsterId()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (RedNameMonsterState(current.PlayId) != ERedNameMonsterState.Checked && current.RecommendWeight > 0 && (current.RecommendWeight > num2 || (current.RecommendWeight == num2 && current.Id > num)))
			{
				num2 = current.RecommendWeight;
				num = current.Id;
			}
		}
		return num;
	}

	public static bool IsAreaAllChecked(int areaId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.AreaId == areaId)
			{
				result = true;
				if (RedNameMonsterState(current.PlayId) != ERedNameMonsterState.Checked)
				{
					return false;
				}
			}
		}
		return result;
	}

	public static int GetRecommendedAreaId()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int recommendedMonsterId = GetRecommendedMonsterId();
		int num = 0;
		int result = 0;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.Id == recommendedMonsterId)
			{
				return current.AreaId;
			}
			if (current.Id > num)
			{
				num = current.Id;
				result = current.AreaId;
			}
		}
		return result;
	}

	public static int GetInitialMapMonsterId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int recommendedMonsterId = GetRecommendedMonsterId();
		if (recommendedMonsterId != 0)
		{
			return recommendedMonsterId;
		}
		int num = 0;
		int num2 = 0;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (current.Id > num)
			{
				num = current.Id;
			}
			if (current.Id > num2 && RedNameMonsterState(current.PlayId) != ERedNameMonsterState.Checked)
			{
				num2 = current.Id;
			}
		}
		if (num2 == 0)
		{
			return num;
		}
		return num2;
	}

	public static int GetInitialMapMarkId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int initialMapMonsterId = GetInitialMapMonsterId();
		if (initialMapMonsterId != 0)
		{
			Nullable val = RedNameMonsterConfig.Instance.TryGetRedNameMonsterConfig(initialMapMonsterId);
			if (!val.HasValue)
			{
				return 0;
			}
			RedNameMonster valueOrDefault = val.GetValueOrDefault();
			return valueOrDefault.MarkId;
		}
		return 0;
	}

	public static void OpenActivityWorldMap(int markId)
	{
		if (markId <= 0)
		{
			Log.Instance.Warn((ELogModule)358, (ELogAuthor)107, "[OpenActivityWorldMap] 标记ID为0，标记聚焦失败！", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
			return;
		}
		int markMapConfigId = MapModel.Instance.GetMarkMapConfigId(markId, EMarkType.RedNameMonster);
		WorldMapViewOpenParams mapOpenParam = new WorldMapViewOpenParams
		{
			MapId = markMapConfigId,
			MarkId = markId,
			MarkType = EMarkType.RedNameMonster,
			IsNotFocal = true,
			IsNotFocusTween = true,
			SkipToExtraUiName = EWorldMapExtraUiPanelName.RedNameMonsterMap
		};
		WorldMapController.Instance.OpenExtraUi(EWorldMapExtraUiPanelName.RedNameMonsterMap, mapOpenParam);
	}

	public static void ReportBtnClick(ERedNameMonsterBtnType btnType, int markId = 0)
	{
		RedNameMonsterBtnClickLogData logData = new RedNameMonsterBtnClickLogData
		{
			i_btn_id = (int)btnType,
			i_mark_id = ((btnType == ERedNameMonsterBtnType.FastTravel) ? markId : 0)
		};
		LogReportController.Instance.LogReport(logData);
	}

	public static void ReportEnterBattle(int monsterId)
	{
		RedNameMonsterEnterBattleLogData redNameMonsterEnterBattleLogData = new RedNameMonsterEnterBattleLogData
		{
			i_monster_id = monsterId
		};
		List<EntityHandle> teamNormalRoleEntities = SceneTeamModel.Instance.GetTeamNormalRoleEntities(onlyMyRole: true);
		for (int i = 0; i < teamNormalRoleEntities.Count; i++)
		{
			WorldEntity entity = teamNormalRoleEntities[i].Entity;
			if (entity == null || !((ObjectBase)entity).Valid)
			{
				continue;
			}
			CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				int roleId = component.GetRoleId();
				if (roleId > 0)
				{
					redNameMonsterEnterBattleLogData.o_team_character.Add(roleId);
				}
			}
		}
		LogReportController.Instance.LogReport(redNameMonsterEnterBattleLogData);
	}
}
