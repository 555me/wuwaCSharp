using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FunctionConfig : ConfigBase
{
	private static FunctionConfig? _Instance;

	public static FunctionConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public IReadOnlyList<PlayerExp>? GetRangePlayerExpConfig(int sourceLevel, int targetLevel)
	{
		return ConfigPlayerExpByPlayerLevelArea.GetConfigList(sourceLevel, targetLevel, true);
	}

	public Nullable GetPlayerLevelConfig(int playerLevel)
	{
		return ConfigPlayerExpByPlayerLevel.GetConfig(playerLevel, true);
	}

	public IReadOnlyList<FunctionMenu>? GetAllFunctionList()
	{
		return ConfigFunctionMenuAll.GetConfigList(true);
	}

	public Nullable GetFunctionConfig(int functionId)
	{
		return ConfigFunctionMenuByFunctionId.GetConfig(functionId, true);
	}

	public Nullable GetFunctionCondition(int functionId)
	{
		return ConfigFunctionConditionByFunctionId.GetConfig(functionId, true);
	}

	public int GetDifferenceExp(int sourceLevel, int sourceExp, int targetLevel, int targetExp)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IReadOnlyList<PlayerExp> configList = ConfigPlayerExpByPlayerLevelArea.GetConfigList(sourceLevel, targetLevel, true);
		if (configList != null)
		{
			foreach (PlayerExp item in configList)
			{
				PlayerExp current = item;
				num += current.LevelExp;
			}
		}
		return num - sourceExp + targetExp;
	}

	public string? GetFunctionIconPath(int functionId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable functionConfig = GetFunctionConfig(functionId);
		if (!functionConfig.HasValue)
		{
			return null;
		}
		if (functionId == 10001)
		{
			return GetRoleFunctionIconPath();
		}
		FunctionMenu value = functionConfig.Value;
		return value.FunctionIcon;
	}

	public string GetRoleFunctionIconPath()
	{
		int sex = WorldLevelModel.Instance.Sex;
		string resourceId = "SP_FuncIconRole";
		if (sex == 0)
		{
			resourceId = "SP_FuncIconRole2";
		}
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	public string GetFightIconResonancePath()
	{
		int sex = WorldLevelModel.Instance.Sex;
		string resourceId = "SP_FightIconResonance";
		if (sex == 0)
		{
			resourceId = "SP_FightIconResonance2";
		}
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}

	public static FunctionConfig GetOrCreateInstance()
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
		_Instance = new FunctionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FunctionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
