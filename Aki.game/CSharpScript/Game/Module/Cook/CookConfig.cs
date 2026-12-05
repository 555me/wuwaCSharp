using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Cook;

[Config(0)]
public class CookConfig : ConfigBase
{
	private static CookConfig? _Instance;

	public static CookConfig Instance => _Instance;

	public string GetLocalText(string id)
	{
		return ConfigMultiTextLang.GetLocalTextNew(id, (string)null) ?? "";
	}

	public CookFormula GetCookFormulaByFormulaItemId(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookFormulaByFormulaItemId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "烹饪配方获取失败，请检查烹饪配方配置表是否正确", new ReadOnlySpan<(string, object)>(("FormulaItemId=", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<CookFormula>? GetCookFormula()
	{
		return ConfigCookFormulaAll.GetConfigList(true);
	}

	public CookFormula GetCookFormulaById(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookFormulaById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "烹饪配方获取失败，请检查烹饪配方配置表是否正确", new ReadOnlySpan<(string, object)>(("Id=", (object)id)));
		}
		return config.Value;
	}

	public CookProcessed GetCookProcessedById(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookProcessedById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "食材加工获取失败，请检查食材加工配置表是否正确", new ReadOnlySpan<(string, object)>(("Id=", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<CookProcessed> GetCookProcessed()
	{
		IReadOnlyList<CookProcessed> configList = ConfigCookProcessedAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "食材加工列表获取失败，请检查食材加工配置表是否正确", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public CookProcessMsg GetCookProcessMsgById(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookProcessMsgById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "食材加工获取失败，请检查食材加工配置表是否正确", new ReadOnlySpan<(string, object)>(("Id=", (object)id)));
		}
		return config.Value;
	}

	public IReadOnlyList<CookLevel> GetCookLevel()
	{
		IReadOnlyList<CookLevel> configList = ConfigCookLevelAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "获取厨师证书相关配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public CookLevel GetCookLevelByLevel(int level)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookLevelById.GetConfig(level, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "获取目标等级厨师证书相关配置失败", new ReadOnlySpan<(string, object)>(("Id=", (object)level)));
		}
		return config.Value;
	}

	public CookFixTool GetCookFixToolById(int id)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCookFixToolById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "食材修理工具获取失败，请检查食材修理工具配置表是否正确", new ReadOnlySpan<(string, object)>(("Id=", (object)id)));
		}
		return config.Value;
	}

	public static CookConfig GetOrCreateInstance()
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
		_Instance = new CookConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CookConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
