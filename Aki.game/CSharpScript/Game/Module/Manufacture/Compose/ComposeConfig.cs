using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Manufacture.Compose;

[Config(0)]
public class ComposeConfig : ConfigBase
{
	private static ComposeConfig? _Instance;

	public static ComposeConfig Instance => _Instance;

	public string GetLocalText(string id)
	{
		return ConfigMultiTextLang.GetLocalTextNew(id, (string)null) ?? "";
	}

	public Nullable GetSynthesisFormulaByFormulaItemId(int id)
	{
		Nullable config = ConfigSynthesisFormulaByFormulaItemId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)179, (ELogAuthor)50, "合成配方获取失败，请检查合成配方配置表是否正确", new ReadOnlySpan<(string, object)>(("FormulaItemId", (object)id)));
		}
		return config;
	}

	public Nullable GetSynthesisFormulaByItemId(int itemId)
	{
		return ConfigSynthesisFormulaByItemId.GetConfig(itemId, true);
	}

	public Nullable GetSynthesisFormulaById(int id)
	{
		Nullable config = ConfigSynthesisFormulaById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)179, (ELogAuthor)50, "合成配方获取失败，请检查合成配方配置表是否正确", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SynthesisFormula>? GetComposeListByType(int type)
	{
		IReadOnlyList<SynthesisFormula> configList = ConfigSynthesisFormulaByFormulaType.GetConfigList(type, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)179, (ELogAuthor)50, "获取对应类型合成数据失败，请检查合成配方配置表是否正确", new ReadOnlySpan<(string, object)>(("FormulaType", (object)type)));
		}
		return configList;
	}

	public IReadOnlyList<MaterialReplace>? GetExchangeList()
	{
		IReadOnlyList<MaterialReplace> configList = ConfigMaterialReplaceAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)179, (ELogAuthor)5, "获取置换数据列表失败，请检查合成表是否正确", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<SynthesisLevel>? GetComposeLevel()
	{
		IReadOnlyList<SynthesisLevel> configList = ConfigSynthesisLevelAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)179, (ELogAuthor)50, "获取制药证书相关配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetConditionInfo(int upConditionId)
	{
		return ConfigConditionGroupById.GetConfig(upConditionId, true);
	}

	public IReadOnlyList<MaterialReplace>? GetExchangeByGroupId(int groupId)
	{
		return ConfigMaterialReplaceByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetExchangeParamById(int id)
	{
		return ConfigExchangeParamById.GetConfig(id, true);
	}

	public Nullable GetExchangeTypeById(int id)
	{
		return ConfigExchangeTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<ExchangeType>? GetExchangeTypeList()
	{
		return ConfigExchangeTypeAll.GetConfigList(true);
	}

	public static ComposeConfig GetOrCreateInstance()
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
		_Instance = new ComposeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComposeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
