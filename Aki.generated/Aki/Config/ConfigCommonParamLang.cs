using System;
using System.Collections.Generic;
using Aki.Common.Proxy;

namespace Aki.Config;

public class ConfigCommonParamLang : IQueryLocalText, IConfigQuery, IStaticVariableResetter
{
	private const string DB = "lang_common_param.db";

	private const string TABLE = "CommonParam";

	private const string COMMAND = "select content from `CommonParam` where id = ?";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static Dictionary<int, Dictionary<string, string>>? LangCache;

	static ConfigCommonParamLang()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[3]
		{
			("数据库", "lang_common_param.db"),
			("表名", "CommonParam"),
			("语句", "select content from `CommonParam` where id = ?")
		});
		LangCache = new Dictionary<int, Dictionary<string, string>>();
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		LangCache = null;
	}

	public static void Init()
	{
		ConfigCommon.GetLangStatementId("CommonParam", "lang_common_param.db", "select content from `CommonParam` where id = ?", "");
	}

	public static string? GetLocalText(int id, string? culture = null)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		if (LanguageSystem.Instance.GmShowLanguageKey)
		{
			string cultureOrDefault = LanguageSystem.Instance.GetCultureOrDefault(culture);
			return $"CommonParam|{id}|{cultureOrDefault}";
		}
		if (!LangCache.TryGetValue(id, out Dictionary<string, string> value))
		{
			value = new Dictionary<string, string>();
			LangCache[id] = value;
		}
		string cultureOrDefault2 = LanguageSystem.Instance.GetCultureOrDefault(culture);
		if (value.TryGetValue(cultureOrDefault2, out var value2))
		{
			return value2;
		}
		int langStatementId = ConfigCommon.GetLangStatementId("CommonParam", "lang_common_param.db", "select content from `CommonParam` where id = ?", culture);
		if (!ConfigCommon.CheckStatement(langStatementId, new LogList<(string, object)>()))
		{
			return null;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("传入语言", (object)culture));
		((List<(string, object)>)(object)LogPair).Add(("查询语言", (object)cultureOrDefault2));
		((List<(string, object)>)(object)LogPair).Add(("文本Id", (object)id));
		if (!ConfigCommon.BindInt(langStatementId, 1, id, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
			return null;
		}
		if (ConfigCommon.Step(langStatementId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
			return null;
		}
		var (flag, array) = ConfigCommon.GetValue(langStatementId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag || array == null)
		{
			ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
			return null;
		}
		DeserializeConfigResult<string> val = DeserializeConfig.Instance.ParseString(array, 0, (LogList<(string, object)>)(object)LogPair);
		if (!val.Success)
		{
			ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
			return null;
		}
		value2 = (value[cultureOrDefault2] = val.Value);
		ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
		return value2;
	}
}
