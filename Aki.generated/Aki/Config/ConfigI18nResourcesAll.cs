using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigI18nResourcesAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_i18nresources.db";

	private const string FILE = "i.i18n资源.xlsx";

	private const string TABLE = "I18nResources";

	private const string COMMAND = "select BinData from `I18nResources`";

	private const string KEY_PREFIX = "I18nResourcesAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigI18nResourcesAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_i18nresources.db"),
			("文件", "i.i18n资源.xlsx"),
			("表名", "I18nResources"),
			("语句", "select BinData from `I18nResources`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_i18nresources.db", "select BinData from `I18nResources`");
	}

	public static IReadOnlyList<I18nResources>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<I18nResources> readOnlyList = (IReadOnlyList<I18nResources>)ConfigCommon.GetConfig("I18nResourcesAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<I18nResources> list = new List<I18nResources>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			I18nResources rootAsI18nResources = I18nResources.GetRootAsI18nResources(new ByteBuffer(array));
			list.Add(rootAsI18nResources);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("I18nResourcesAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
