using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGmOrderConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gm.db";

	private const string FILE = "g.GM.xlsx";

	private const string TABLE = "GmOrderConfig";

	private const string COMMAND = "select BinData from `GmOrderConfig`";

	private const string KEY_PREFIX = "GmOrderConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGmOrderConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gm.db"),
			("文件", "g.GM.xlsx"),
			("表名", "GmOrderConfig"),
			("语句", "select BinData from `GmOrderConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gm.db", "select BinData from `GmOrderConfig`");
	}

	public static IReadOnlyList<GmOrderConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GmOrderConfig> readOnlyList = (IReadOnlyList<GmOrderConfig>)ConfigCommon.GetConfig("GmOrderConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GmOrderConfig> list = new List<GmOrderConfig>();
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
			GmOrderConfig rootAsGmOrderConfig = GmOrderConfig.GetRootAsGmOrderConfig(new ByteBuffer(array));
			list.Add(rootAsGmOrderConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GmOrderConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
