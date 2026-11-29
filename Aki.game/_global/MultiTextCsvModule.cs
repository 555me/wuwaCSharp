using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Aki.Config;
using UnrealEngine;

public class MultiTextCsvModule : Singleton
{
	private readonly HashSet<string> CacheCsvNameSet = new HashSet<string>();

	private readonly Dictionary<string, Dictionary<string, string>> MultiTextMap = new Dictionary<string, Dictionary<string, string>>();

	[StaticVariableRuleIgnore]
	private static readonly Regex TermHyperlinkRegex;

	private static MultiTextCsvModule? _instance;

	public static MultiTextCsvModule Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new MultiTextCsvModule();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private string ReplaceTermHyperlink(string text)
	{
		return TermHyperlinkRegex.Replace(text, (Match m) =>
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			string value = m.Groups["Term"].Value;
			Nullable config = ConfigTermConfigByKey.GetConfig(value, true);
			if (!config.HasValue)
			{
				return m.Value;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler.AppendLiteral("<te href=");
			TermConfig value2 = config.Value;
			defaultInterpolatedStringHandler.AppendFormatted(value2.Id);
			defaultInterpolatedStringHandler.AppendLiteral(">");
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral("</te>");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		});
	}

	private void AnalyzeCsvContent(string csvContent)
	{
		List<List<string>> list = StringUtils.ParseCsvContent(csvContent);
		List<string> list2 = list[1];
		for (int i = 8; i < list.Count; i++)
		{
			List<string> list3 = list[i];
			if (list3.Count < 2)
			{
				continue;
			}
			string text = list3[1];
			if (StringUtils.IsBlank(text))
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int j = 0; j < list3.Count; j++)
			{
				string text2 = list3[j];
				if (j > 1)
				{
					string text3 = ReplaceTermHyperlink(text2.Replace("\\n", "\n"));
					dictionary[list2[j]] = text3 ?? "test/NoLocalTextNoLocalTextNoLocalText";
				}
			}
			MultiTextMap[text] = dictionary;
		}
	}

	private void AnalyzeCsvContentWithParam(string csvContent, int csvLangIndex, int csvStartIndex, int csvStartIdIndex)
	{
		List<List<string>> list = StringUtils.ParseCsvContent(csvContent);
		List<string> list2 = list[csvLangIndex];
		for (int i = csvStartIndex; i < list.Count; i++)
		{
			List<string> list3 = list[i];
			if (list3.Count < 2)
			{
				continue;
			}
			string text = list3[csvStartIdIndex];
			if (StringUtils.IsBlank(text))
			{
				continue;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int j = 0; j < list3.Count; j++)
			{
				string text2 = list3[j];
				if (j > csvStartIdIndex)
				{
					string text3 = ReplaceTermHyperlink(text2.Replace("\\n", "\n"));
					dictionary[list2[j]] = text3 ?? "test/NoLocalTextNoLocalTextNoLocalText";
				}
			}
			MultiTextMap[text] = dictionary;
		}
	}

	public void RegisterTextLocalConfig(string csvPath, bool isReload = false)
	{
		if (isReload || !CacheCsvNameSet.Contains(csvPath))
		{
			CacheCsvNameSet.Add(csvPath);
			string csvContent = "";
			UKuroStaticLibrary.LoadFileToString(ref csvContent, csvPath);
			AnalyzeCsvContent(csvContent);
		}
	}

	public void RegisterTextLocalConfigWithParam(string csvPath, bool isReload = false, int csvLangIndex = 1, int csvStartIndex = 8, int csvStartIdIndex = 2)
	{
		if (isReload || !CacheCsvNameSet.Contains(csvPath))
		{
			CacheCsvNameSet.Add(csvPath);
			string csvContent = "";
			UKuroStaticLibrary.LoadFileToString(ref csvContent, csvPath);
			AnalyzeCsvContentWithParam(csvContent, csvLangIndex, csvStartIndex, csvStartIdIndex);
		}
	}

	public string GetLocalText(string stringKey)
	{
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		if (MultiTextMap.TryGetValue(stringKey, out Dictionary<string, string> value) && value.Count > 0 && value.TryGetValue(packageLanguage, out var value2))
		{
			return value2;
		}
		return stringKey;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		MultiTextCsvModule? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static MultiTextCsvModule()
	{
		TermHyperlinkRegex = new Regex("<a href=(?<Term>[^>]+)></a>", RegexOptions.None);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
