using Aki.Common.Proxy;

namespace CSharpScript.Core.Utils;

public class GeneratedUtils
{
	public static void Init()
	{
		Log.SetInstance((ILog)(object)Log.Instance);
		Stat.CreateNoFlameGraphFunc = Stat.CreateNoFlameGraph;
		ConfigCommon.InitDataStatementFunc = ConfigCommon.InitDataStatement;
		ConfigCommon.CheckStatementFunc = ConfigCommon.CheckStatement;
		ConfigCommon.BindIntFunc = ConfigCommon.BindInt;
		ConfigCommon.StepFunc = ConfigCommon.Step;
		ConfigCommon.GetValueFunc = ConfigCommon.GetValue;
		ConfigCommon.GetValueIntFunc = ConfigCommon.GetValueInt;
		ConfigCommon.ResetFunc = ConfigCommon.Reset;
		ConfigCommon.BindStringFunc = ConfigCommon.BindString;
		ConfigCommon.GetLangStatementIdFunc = ConfigCommon.GetLangStatementId;
		ConfigCommon.ClearLangAllStatementIdAction = ConfigCommon.ClearLangAllStatementId;
		ConfigCommon.BindBoolFunc = ConfigCommon.BindBool;
		ConfigCommon.BindFloat64Func = ConfigCommon.BindFloat64;
		ConfigCommon.BindBigIntFunc = ConfigCommon.BindBigInt;
		ConfigCommon.GetConfigFunc = ConfigCommon.GetConfig;
		ConfigCommon.SaveConfigAction = ConfigCommon.SaveConfig;
		ConfigCommon.GetConfigBufferFunc = ConfigCommon.GetConfigBuffer;
		ConfigCommon.SaveConfigBufferAction = ConfigCommon.SaveConfigBuffer;
		ConfigCommon.AllConfigStatementStat = (IStat)(object)ConfigCommon.AllConfigStatementStat;
		DeserializeConfig.SetInstance((IDeserializeConfigProxy)(object)DeserializeConfig.Instance);
		LanguageSystem.SetInstance((ILanguageSystemProxy)(object)LanguageSystem.Instance);
	}

	public static void Clear()
	{
		ConfigCommon.InitDataStatementFunc = null;
		ConfigCommon.CheckStatementFunc = null;
		ConfigCommon.BindIntFunc = null;
		ConfigCommon.StepFunc = null;
		ConfigCommon.GetValueFunc = null;
		ConfigCommon.GetValueIntFunc = null;
		ConfigCommon.ResetFunc = null;
		ConfigCommon.BindStringFunc = null;
		ConfigCommon.GetLangStatementIdFunc = null;
		ConfigCommon.ClearLangAllStatementIdAction = null;
		ConfigCommon.BindBoolFunc = null;
		ConfigCommon.BindFloat64Func = null;
		ConfigCommon.BindBigIntFunc = null;
		ConfigCommon.GetConfigFunc = null;
		ConfigCommon.SaveConfigAction = null;
		ConfigCommon.GetConfigBufferFunc = null;
		ConfigCommon.SaveConfigBufferAction = null;
		ConfigCommon.AllConfigStatementStat = null;
		DeserializeConfig.SetInstance((IDeserializeConfigProxy)null);
		LanguageSystem.SetInstance((ILanguageSystemProxy)null);
		Log.SetInstance((ILog)null);
		Stat.CreateNoFlameGraphFunc = null;
	}
}
