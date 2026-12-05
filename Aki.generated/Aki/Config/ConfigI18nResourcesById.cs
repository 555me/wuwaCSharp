using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigI18nResourcesById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_i18nresources.db";

	private const string FILE = "i.i18n资源.xlsx";

	private const string TABLE = "I18nResources";

	private const string COMMAND = "select BinData from `I18nResources` where Id=?";

	private const string KEY_PREFIX = "I18nResourcesById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigI18nResourcesById()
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
			("语句", "select BinData from `I18nResources` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_i18nresources.db", "select BinData from `I18nResources` where Id=?");
	}

	public static I18nResources? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("I18nResourcesById#" + p0Id);
			if (configBuffer != null)
			{
				return I18nResources.GetRootAsI18nResources(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		I18nResources rootAsI18nResources = I18nResources.GetRootAsI18nResources(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("I18nResourcesById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsI18nResources;
	}
}
