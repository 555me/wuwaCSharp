using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSurvivorsTemplateAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_survivors.db";

	private const string FILE = "x.幸存者_怪物.xlsx";

	private const string TABLE = "SurvivorsTemplate";

	private const string COMMAND = "select BinData from `SurvivorsTemplate`";

	private const string KEY_PREFIX = "SurvivorsTemplateAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSurvivorsTemplateAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_survivors.db"),
			("文件", "x.幸存者_怪物.xlsx"),
			("表名", "SurvivorsTemplate"),
			("语句", "select BinData from `SurvivorsTemplate`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_survivors.db", "select BinData from `SurvivorsTemplate`");
	}

	public static IReadOnlyList<SurvivorsTemplate>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SurvivorsTemplate> readOnlyList = (IReadOnlyList<SurvivorsTemplate>)ConfigCommon.GetConfig("SurvivorsTemplateAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SurvivorsTemplate> list = new List<SurvivorsTemplate>();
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
			SurvivorsTemplate rootAsSurvivorsTemplate = SurvivorsTemplate.GetRootAsSurvivorsTemplate(new ByteBuffer(array));
			list.Add(rootAsSurvivorsTemplate);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SurvivorsTemplateAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
