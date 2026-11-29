using System;
using System.Collections.Generic;
using Aki.Common.Proxy;

namespace Aki.Config;

public class ConfigHotPatchTextLang : IQueryLocalText, IConfigQuery, IStaticVariableResetter, IQueryLocalTextNew
{
	private const string TEXT_NOT_FOUND = "text not found";

	private const string DB = "lang_hot_patch.db";

	private const string TABLE = "HotPatchText";

	private const string COMMAND = "select content from `HotPatchText` where id = ?";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static Dictionary<string, Dictionary<string, string>>? LangCache;

	private static int HandleId;

	static ConfigHotPatchTextLang()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[3]
		{
			("数据库", "lang_hot_patch.db"),
			("表名", "HotPatchText"),
			("语句", "select content from `HotPatchText` where id = ?")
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
		HandleId = ConfigCommon.GetLangStatementId("HotPatchText", "lang_hot_patch.db", "select content from `HotPatchText` where id = ?", "");
	}

	public static string? GetLocalText(int id, string? culture = null)
	{
		return null;
	}

	public static string? GetLocalTextNew(string id, string? culture = null)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		if (LanguageSystem.Instance.GmShowLanguageKey)
		{
			string cultureOrDefault = LanguageSystem.Instance.GetCultureOrDefault(culture);
			return $"{"HotPatchText"}|{id}|{cultureOrDefault}";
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
		int langStatementId = ConfigCommon.GetLangStatementId("HotPatchText", "lang_hot_patch.db", "select content from `HotPatchText` where id = ?", cultureOrDefault2);
		if (!ConfigCommon.CheckStatement(langStatementId, new LogList<(string, object)>()) || !ConfigCommon.BindString(langStatementId, 1, id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(langStatementId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DeserializeConfigResult<string> val = DeserializeConfig.Instance.ParseStringRange(array, 0, array.Length, (LogList<(string, object)>)(object)LogPair);
		ConfigCommon.Reset(langStatementId, new LogList<(string, object)>());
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

	public static void ClearHotPatchTextLangStatementIdsAndCache()
	{
		ConfigCommon.ClearLangAllStatementId("HotPatchText", "lang_hot_patch.db");
		LangCache?.Clear();
	}
}
