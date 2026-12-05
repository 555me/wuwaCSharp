using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;

[Model(0)]
public class MultiMotorModel : ModelBase
{
	public int ActivityId;

	public long StartFlowTime;

	private static MultiMotorModel? _Instance;

	public MultiMotorData? ActivityData
	{
		get
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(ActivityId);
			if (activityById == null)
			{
				return null;
			}
			return activityById as MultiMotorData;
		}
	}

	public static MultiMotorModel Instance => _Instance;

	public List<int> GetCurrentOpenActivityAllLevel()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<OnlineMotorLevel>? allMotorMultiParkourLevel = MultiMotorConfig.Instance.GetAllMotorMultiParkourLevel();
		List<int> list = new List<int>();
		IReadOnlyList<OnlineMotorLevel> readOnlyList = allMotorMultiParkourLevel;
		foreach (OnlineMotorLevel item in readOnlyList ?? new List<OnlineMotorLevel>())
		{
			OnlineMotorLevel current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public bool GetLevelUnLock(int levelId)
	{
		return (ActivityData?.LevelDataMap.GetValueOrDefault(levelId))?.IsUnLock ?? false;
	}

	public Dictionary<int, int>? GetLevelRankBattleMap()
	{
		if (ActivityData == null)
		{
			return null;
		}
		return ActivityData.LevelBattleRankMap;
	}

	public bool CheckInMultiMotorEditFormationState()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = BattleTeamModel.Instance.Context.GetDungeonConfig();
		if (!dungeonConfig.HasValue)
		{
			return false;
		}
		InstanceDungeon value = dungeonConfig.Value;
		return value.InstSubType == 57;
	}

	public static MultiMotorModel GetOrCreateInstance()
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
		_Instance = new MultiMotorModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MultiMotorModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
