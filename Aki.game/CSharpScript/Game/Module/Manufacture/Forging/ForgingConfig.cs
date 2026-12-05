using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Manufacture.Forging;

[Config(0)]
public class ForgingConfig : ConfigBase
{
	private static ForgingConfig? _Instance;

	public static ForgingConfig Instance => _Instance;

	public string GetLocalText(string id)
	{
		return ConfigMultiTextLang.GetLocalTextNew(id, (string)null) ?? "";
	}

	public Nullable GetForgeFormulaByFormulaItemId(int id)
	{
		Nullable config = ConfigForgeFormulaByFormulaItemId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)177, (ELogAuthor)50, "锻造配方获取失败，请检查锻造配方配置表是否正确", new ReadOnlySpan<(string, object)>(("FormulaItemId=", (object)id)));
		}
		return config;
	}

	public Nullable GetForgeFormulaById(int id)
	{
		Nullable config = ConfigForgeFormulaById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)177, (ELogAuthor)50, "锻造配方获取失败，请检查锻造配方配置表是否正确", new ReadOnlySpan<(string, object)>(("Id=", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<ForgeFormula>? GetForgeList()
	{
		IReadOnlyList<ForgeFormula> configList = ConfigForgeFormulaAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)177, (ELogAuthor)50, "获取对应类型锻造数据列表失败，请检查锻造配方配置表是否正确", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<ForgeFormula>? GetForgeListByType(int type)
	{
		IReadOnlyList<ForgeFormula> configList = ConfigForgeFormulaByTypeId.GetConfigList(type, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)177, (ELogAuthor)50, "获取对应类型锻造数据失败，请检查锻造配方配置表是否正确", new ReadOnlySpan<(string, object)>(("TypeId=", (object)type)));
		}
		return configList;
	}

	public static ForgingConfig GetOrCreateInstance()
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
		_Instance = new ForgingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ForgingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
