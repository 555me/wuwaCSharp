using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Advice;

[Config(0)]
public class AdviceConfig : ConfigBase
{
	private static AdviceConfig? _Instance;

	public static AdviceConfig Instance => _Instance;

	public IReadOnlyList<AdviceSentence>? GetAdviceSentenceConfigs()
	{
		return ConfigAdviceSentenceAll.GetConfigList(true);
	}

	public Nullable GetAdviceSentenceConfig(int sentenceId)
	{
		return ConfigAdviceSentenceById.GetConfig(sentenceId, true);
	}

	public IReadOnlyList<AdviceConjunction>? GetAdviceConjunctionConfigs()
	{
		return ConfigAdviceConjunctionAll.GetConfigList(true);
	}

	public Nullable GetAdviceConjunctionConfig(int conjunctionId)
	{
		return ConfigAdviceConjunctionById.GetConfig(conjunctionId, true);
	}

	public Nullable GetAdviceSpecialParams(int id)
	{
		return ConfigAdviceParamsById.GetConfig(id, true);
	}

	public string? GetAdviceSpecialParamsContent(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceSpecialParams = GetAdviceSpecialParams(id);
		if (adviceSpecialParams.HasValue)
		{
			AdviceParams value = adviceSpecialParams.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Content, (string)null);
		}
		return null;
	}

	public IReadOnlyList<AdviceWord>? GetAdviceWordConfigs()
	{
		return ConfigAdviceWordAll.GetConfigList(true);
	}

	public IReadOnlyList<AdviceWord>? GetAdviceWordConfigsByType(int typeId)
	{
		return ConfigAdviceWordByType.GetConfigList(typeId, true);
	}

	public Nullable GetAdviceWordConfig(int adviceWord)
	{
		return ConfigAdviceWordById.GetConfig(adviceWord, true);
	}

	public int GetAdviceMotionDefaultConfigId()
	{
		return -1;
	}

	public IReadOnlyList<AdviceWordType>? GetAdviceWordTypeConfigs()
	{
		return ConfigAdviceWordTypeAll.GetConfigList(true);
	}

	public Nullable GetAdviceWordTypeConfig(int adviceWordType)
	{
		return ConfigAdviceWordTypeById.GetConfig(adviceWordType, true);
	}

	public int? GetAdviceWordType(int wordId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceWordConfig = GetAdviceWordConfig(wordId);
		if (!adviceWordConfig.HasValue)
		{
			return null;
		}
		AdviceWord valueOrDefault = adviceWordConfig.GetValueOrDefault();
		return valueOrDefault.Type;
	}

	public string? GetAdviceSentenceText(int sentenceId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceSentenceConfig = GetAdviceSentenceConfig(sentenceId);
		if (adviceSentenceConfig.HasValue)
		{
			AdviceSentence value = adviceSentenceConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null);
		}
		return null;
	}

	public string? GetAdviceConjunctionText(int conjunctionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceConjunctionConfig = GetAdviceConjunctionConfig(conjunctionId);
		if (adviceConjunctionConfig.HasValue)
		{
			AdviceConjunction value = adviceConjunctionConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null);
		}
		return null;
	}

	public string? GetAdviceWordText(int wordId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceWordConfig = GetAdviceWordConfig(wordId);
		if (adviceWordConfig.HasValue)
		{
			AdviceWord value = adviceWordConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null);
		}
		return null;
	}

	public string? GetAdviceTypeText(int typeId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceWordTypeConfig = GetAdviceWordTypeConfig(typeId);
		if (adviceWordTypeConfig.HasValue)
		{
			AdviceWordType value = adviceWordTypeConfig.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		}
		return null;
	}

	public int GetAdviceViewCloseDistance()
	{
		return ConfigCommonParamById.GetIntConfig("CloseAdviceViewEntityDistance").GetValueOrDefault();
	}

	public string? GetAdviceInteractText()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable adviceSpecialParams = GetAdviceSpecialParams(-2);
		if (adviceSpecialParams.HasValue)
		{
			AdviceParams value = adviceSpecialParams.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null);
		}
		return null;
	}

	public int GetAdviceDefaultModelConfigId()
	{
		return ConfigCommonParamById.GetIntConfig("AdviceInteractDefaultModel").GetValueOrDefault();
	}

	public int GetAdviceHighNum()
	{
		return ConfigCommonParamById.GetIntConfig("AdviceHighNum").GetValueOrDefault();
	}

	public int GetAdviceLikeShowMax()
	{
		return ConfigCommonParamById.GetIntConfig("AdviceShowMax").GetValueOrDefault();
	}

	public int GetAdviceDefaultModelConfig()
	{
		return ConfigCommonParamById.GetIntConfig("AdviceShowModel").GetValueOrDefault();
	}

	public int GetAdviceCannotPutDistance()
	{
		return ConfigCommonParamById.GetIntConfig("AdviceCannotPutDistance").GetValueOrDefault();
	}

	public string GetAdviceModelMat()
	{
		return ConfigCommonParamById.GetStringConfig("AdviceModelMat") ?? "";
	}

	public IReadOnlyList<int>? GetAdviceCannotPutArea()
	{
		return ConfigCommonParamById.GetIntArrayConfig("AdviceIgnoreArea");
	}

	public string GetAdviceCreateText(int index)
	{
		string text = "";
		return index switch
		{
			0 => ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("AdviceCreate_1"), (string)null), 
			1 => ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("AdviceCreate_2"), (string)null), 
			_ => ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("AdviceCreate_3"), (string)null), 
		};
	}

	public string GetAdviceTemplateText()
	{
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("AdviceCreate_Template"), (string)null);
	}

	public static AdviceConfig GetOrCreateInstance()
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
		_Instance = new AdviceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdviceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
