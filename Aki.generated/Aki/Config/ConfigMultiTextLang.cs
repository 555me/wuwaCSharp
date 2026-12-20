using System;
using System.Collections.Generic;
using Aki.Common.Proxy;

namespace Aki.Config;

public class ConfigMultiTextLang : IQueryLocalText, IConfigQuery, IStaticVariableResetter, IQueryLocalTextNew
{
	private const string TEXT_NOT_FOUND = "text not found";

	private const string DB = "lang_multi_text.db";

	private const string TABLE = "MultiText";

	private const string COMMAND = "select content from `MultiText` where id = ?";

	private static readonly string[] SUB_DB_NAMES;

	private const string COMMAND_WITH_REDIRECT_DB = "select content,redirectdbindex from `MultiText` where id = ?";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static Dictionary<string, Dictionary<string, string>>? LangCache;

	private static int HandleId;

	static ConfigMultiTextLang()
	{
		SUB_DB_NAMES = new string[2] { "lang_multi_text_1sthalf.db", "lang_multi_text_2ndhalf.db" };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[3]
		{
			("数据库", "lang_multi_text.db"),
			("表名", "MultiText"),
			("语句", "select content from `MultiText` where id = ?")
		});
		LangCache = new Dictionary<string, Dictionary<string, string>>();
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		LangCache = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.GetLangStatementId("MultiText", "lang_multi_text.db", "select content,redirectdbindex from `MultiText` where id = ?", "");
	}

	public static string? GetLocalText(int id, string? culture = null)
	{
		return null;
	}

	public static string? GetLocalTextNew(string id, string? culture = null)
	{
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		if (LanguageSystem.Instance.GmShowLanguageKey)
		{
			string cultureOrDefault = LanguageSystem.Instance.GetCultureOrDefault(culture);
			return $"{"MultiText"}|{id}|{cultureOrDefault}";
		}
		if (!LangCache.TryGetValue(id, out var value))
		{
			value = new Dictionary<string, string>();
			LangCache[id] = value;
		}
		string cultureOrDefault2 = LanguageSystem.Instance.GetCultureOrDefault(culture);
		if (value.TryGetValue(cultureOrDefault2, out var value2))
		{
			return value2;
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("传入语言", (object)culture));
		((List<(string, object)>)(object)LogPair).Add(("查询语言", (object)cultureOrDefault2));
		((List<(string, object)>)(object)LogPair).Add(("文本Id", (object)id));
		int num = ConfigCommon.GetLangStatementId("MultiText", "lang_multi_text.db", "select content,redirectdbindex from `MultiText` where id = ?", cultureOrDefault2);
		if (!ConfigCommon.CheckStatement(num, new LogList<(string, object)>()) || !ConfigCommon.BindString(num, 1, id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(num, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(num, new LogList<(string, object)>());
			return null;
		}
		var (flag, num2) = ConfigCommon.GetValueInt(num, 1, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(num, new LogList<(string, object)>());
			return null;
		}
		if (num2 > 0)
		{
			int langStatementId = ConfigCommon.GetLangStatementId("MultiText", SUB_DB_NAMES[num2.Value - 1], "select content from `MultiText` where id = ?", cultureOrDefault2);
			((List<(string, object)>)(object)LogPair).Add(("子数据库", (object)SUB_DB_NAMES[num2.Value - 1]));
			if (!ConfigCommon.CheckStatement(langStatementId, new LogList<(string, object)>()) || !ConfigCommon.BindString(langStatementId, 1, id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(langStatementId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
			{
				ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
			}
			else
			{
				ConfigCommon.Reset(num, new LogList<(string, object)>());
				num = langStatementId;
			}
		}
		var (flag2, array) = ConfigCommon.GetValue(num, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag2 || array == null)
		{
			ConfigCommon.Reset(num, new LogList<(string, object)>());
			return null;
		}
		DeserializeConfigResult<string> val = DeserializeConfig.Instance.ParseStringRange(array, 0, array.Length, (LogList<(string, object)>)(object)LogPair);
		ConfigCommon.Reset(num, new LogList<(string, object)>());
		if (!val.Success)
		{
			return null;
		}
		value2 = val.Value;
		if (string.IsNullOrEmpty(value2) && culture != "zh-Hans" && !string.IsNullOrEmpty(GetLocalTextNew(id, "zh-Hans")))
		{
			string text = ((culture == null) ? "" : ("|" + culture));
			value2 = "text not found|" + id + text;
		}
		value[cultureOrDefault2] = value2;
		return value2;
	}

	public static void ClearMultiTextLangStatementIdsAndCache()
	{
		ConfigCommon.ClearLangAllStatementId("MultiText", "lang_multi_text.db");
		string[] sUB_DB_NAMES = SUB_DB_NAMES;
		foreach (string text in sUB_DB_NAMES)
		{
			ConfigCommon.ClearLangAllStatementId("MultiText", text);
		}
		LangCache?.Clear();
	}
}
