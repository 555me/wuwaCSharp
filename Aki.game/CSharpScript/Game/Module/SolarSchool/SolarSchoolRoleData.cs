using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRoleData
{
	private readonly List<SolarSchoolOptions> OptionRows = new List<SolarSchoolOptions>();

	private readonly Dictionary<int, SolarSchoolRoleFavorLevelData> FavorLevelDataMap = new Dictionary<int, SolarSchoolRoleFavorLevelData>();

	public SolarSchoolRole Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int RoleId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolRole config = Config;
			return config.Id;
		}
	}

	public bool IsUnlocked { get; private set; }

	public int FavorValue { get; private set; }

	public int FavorLevel { get; private set; }

	public int MaxFavorReachedOrder { get; private set; }

	public int GiftReceivedCount { get; private set; }

	public SolarSchoolRoleData(SolarSchoolRole config)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public bool Unlock()
	{
		if (IsUnlocked)
		{
			return false;
		}
		IsUnlocked = true;
		return true;
	}

	public int AddFavor(int delta)
	{
		if (delta > 0 && IsFavorFrozen())
		{
			return FavorValue;
		}
		int value = (int)Math.Clamp((long)FavorValue + (long)delta, -2147483648L, 2147483647L);
		FavorValue = ClampFavor(FavorLevel, value);
		return FavorValue;
	}

	public bool IsFavorFrozen()
	{
		if (IsUnlocked && !IsFavorLevelMaxed())
		{
			return !IsLevelPreUnlockConditionPassed(FavorLevel + 1);
		}
		return false;
	}

	public int GetNextLevelPreUnlockConditionId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(RoleId, FavorLevel + 1);
		if (!roleFavorLevel.HasValue)
		{
			return 0;
		}
		SolarSchoolRoleFavorLevel valueOrDefault = roleFavorLevel.GetValueOrDefault();
		return valueOrDefault.PreUnlockConditionId;
	}

	public bool IsLevelPreUnlockConditionPassed(int favorLevel)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(RoleId, favorLevel);
		int num;
		if (!roleFavorLevel.HasValue)
		{
			num = 0;
		}
		else
		{
			SolarSchoolRoleFavorLevel valueOrDefault = roleFavorLevel.GetValueOrDefault();
			num = valueOrDefault.PreUnlockConditionId;
		}
		int num2 = num;
		if (num2 != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(num2);
		}
		return true;
	}

	public bool IsFavorValueFull()
	{
		if (IsUnlocked && FavorLevel < GetMaxFavorLevel())
		{
			return FavorValue >= GetLevelFavorCap(FavorLevel);
		}
		return false;
	}

	public bool IsFavorLevelMaxed()
	{
		return FavorLevel >= GetMaxFavorLevel();
	}

	public int GetCurrentLevelFavorCap()
	{
		return GetLevelFavorCap(FavorLevel);
	}

	public bool LevelUp()
	{
		if (!IsUnlocked || IsFavorLevelMaxed())
		{
			return false;
		}
		if (!IsLevelPreUnlockConditionPassed(FavorLevel + 1))
		{
			return false;
		}
		FavorLevel++;
		FavorValue = 0;
		return true;
	}

	public bool GmSetMaxFavorLevel()
	{
		if (!IsUnlocked || IsFavorLevelMaxed())
		{
			return false;
		}
		FavorLevel = GetMaxFavorLevel();
		FavorValue = 0;
		return true;
	}

	public bool TrySetMaxFavorReachedOrder(int order)
	{
		if (!IsFavorLevelMaxed() || MaxFavorReachedOrder != 0 || order <= 0)
		{
			return false;
		}
		MaxFavorReachedOrder = order;
		return true;
	}

	public void AddGiftReceivedCount()
	{
		GiftReceivedCount = (int)Math.Min((long)GiftReceivedCount + 1L, 2147483647L);
	}

	public void RestoreFromSave(int favorValue, int favorLevel, int maxFavorReachedOrder, int giftReceivedCount)
	{
		IsUnlocked = true;
		FavorLevel = favorLevel;
		FavorValue = ClampFavor(favorLevel, favorValue);
		MaxFavorReachedOrder = 0;
		GiftReceivedCount = Math.Max(0, giftReceivedCount);
		if (IsFavorLevelMaxed())
		{
			MaxFavorReachedOrder = Math.Max(0, maxFavorReachedOrder);
		}
	}

	public void SetOptionRows(List<SolarSchoolOptions>? rows)
	{
		OptionRows.Clear();
		if (rows != null)
		{
			OptionRows.AddRange(rows);
		}
	}

	public List<SolarSchoolOptionInfo> GetOptions()
	{
		return SolarSchoolUtils.CheckOptions(OptionRows);
	}

	public SolarSchoolRoleFavorLevelData? GetFavorLevelData(int favorLevel)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (FavorLevelDataMap.TryGetValue(favorLevel, out SolarSchoolRoleFavorLevelData value))
		{
			return value;
		}
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(RoleId, favorLevel);
		if (!roleFavorLevel.HasValue)
		{
			return null;
		}
		value = new SolarSchoolRoleFavorLevelData(this, roleFavorLevel.Value);
		FavorLevelDataMap.Add(favorLevel, value);
		return value;
	}

	private int GetMaxFavorLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRole config = Config;
		return config.MaxFavorLevel;
	}

	private int ClampFavor(int level, int value)
	{
		if (value < 0)
		{
			return 0;
		}
		int levelFavorCap = GetLevelFavorCap(level);
		if (value > levelFavorCap)
		{
			return levelFavorCap;
		}
		return value;
	}

	private int GetLevelFavorCap(int level)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (level >= GetMaxFavorLevel())
		{
			return 0;
		}
		int num = level + 1;
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(RoleId, num);
		int num2;
		if (!roleFavorLevel.HasValue)
		{
			num2 = 100;
		}
		else
		{
			SolarSchoolRoleFavorLevel valueOrDefault = roleFavorLevel.GetValueOrDefault();
			num2 = valueOrDefault.UpgradeFavorValue;
		}
		int num3 = num2;
		if (num3 < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("roleId", RoleId);
			buffer[1] = ("favorLevel", num);
			buffer[2] = ("upgradeFavorValue", num3);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 好感升级值为负数，按默认值兜底", (ReadOnlySpan<(string, object)>)buffer);
			return 100;
		}
		return num3;
	}
}
