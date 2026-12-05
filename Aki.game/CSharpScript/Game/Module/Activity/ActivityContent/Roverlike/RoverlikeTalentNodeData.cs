using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentNodeData
{
	private readonly List<RoverRogueTalentTree> LevelConfigsInternal = new List<RoverRogueTalentTree>();

	private bool IsFinishPreConditionInternal = true;

	private int CurLevelInternal;

	private bool IsServerUnlockedInternal;

	private int ActiveLevelInternal;

	public Action<bool, bool>? SetNodeToggleState;

	public IReadOnlyList<RoverRogueTalentTree> LevelConfigs => LevelConfigsInternal;

	public RoverRogueTalentTree HeadConfig
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return LevelConfigsInternal[0];
		}
	}

	public int MaxLevel => LevelConfigsInternal.Count;

	public int CurLevel
	{
		get
		{
			return CurLevelInternal;
		}
		set
		{
			if (value < 0)
			{
				CurLevelInternal = 0;
			}
			else if (value > MaxLevel)
			{
				CurLevelInternal = MaxLevel;
			}
			else
			{
				CurLevelInternal = value;
			}
		}
	}

	public bool IsUnLock => IsServerUnlockedInternal;

	public bool IsServerUnlocked
	{
		get
		{
			return IsServerUnlockedInternal;
		}
		set
		{
			IsServerUnlockedInternal = value;
		}
	}

	public int ActiveLevel
	{
		get
		{
			return ActiveLevelInternal;
		}
		set
		{
			ActiveLevelInternal = Math.Max(0, value);
		}
	}

	public int Row
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTalentTree headConfig = HeadConfig;
			return headConfig.Row;
		}
	}

	public int Index
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTalentTree headConfig = HeadConfig;
			return headConfig.Column - 1;
		}
	}

	public ERoverlikeTalentNodeState State
	{
		get
		{
			if (!IsUnLock)
			{
				return ERoverlikeTalentNodeState.Lock;
			}
			if (IsMaxLevel)
			{
				return ERoverlikeTalentNodeState.Full;
			}
			return ERoverlikeTalentNodeState.Unlock;
		}
	}

	public bool IsMaxLevel => CurLevelInternal >= MaxLevel;

	public bool IsFinishPreCondition
	{
		get
		{
			return IsFinishPreConditionInternal;
		}
		set
		{
			IsFinishPreConditionInternal = value;
		}
	}

	public Nullable CurrentLevelConfig
	{
		get
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			if (!IsUnLock)
			{
				return null;
			}
			int num = CurLevelInternal - 1;
			if (num < 0 || num >= LevelConfigsInternal.Count)
			{
				return null;
			}
			return LevelConfigsInternal[num];
		}
	}

	public Nullable NextLevelConfig
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (IsMaxLevel)
			{
				return null;
			}
			return LevelConfigsInternal[CurLevelInternal];
		}
	}

	public int NextLevelCost
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable nextLevelConfig = NextLevelConfig;
			if (!nextLevelConfig.HasValue)
			{
				return 0;
			}
			RoverRogueTalentTree valueOrDefault = nextLevelConfig.GetValueOrDefault();
			return valueOrDefault.Consule;
		}
	}

	public int NextLevelId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable nextLevelConfig = NextLevelConfig;
			if (!nextLevelConfig.HasValue)
			{
				return 0;
			}
			RoverRogueTalentTree valueOrDefault = nextLevelConfig.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public string CurrentDescTextId
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTalentTree val = CurrentLevelConfig ?? HeadConfig;
			return val.Desc;
		}
	}

	public List<string> CurrentDescParams
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return GetConfigParams(CurrentLevelConfig ?? HeadConfig);
		}
	}

	public string NextLevelDescTextId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			Nullable nextLevelConfig = NextLevelConfig;
			object obj;
			if (!nextLevelConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoverRogueTalentTree valueOrDefault = nextLevelConfig.GetValueOrDefault();
				obj = valueOrDefault.Desc;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public List<string> NextLevelDescParams
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			Nullable nextLevelConfig = NextLevelConfig;
			if (!nextLevelConfig.HasValue)
			{
				return new List<string>();
			}
			return GetConfigParams(nextLevelConfig.Value);
		}
	}

	public RoverlikeTalentNodeData(List<RoverRogueTalentTree> levelConfigs)
	{
		LevelConfigsInternal = levelConfigs;
	}

	private static List<string> GetConfigParams(RoverRogueTalentTree config)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < config.ParamsLength; i++)
		{
			list.Add(config.Params(i));
		}
		return list;
	}
}
