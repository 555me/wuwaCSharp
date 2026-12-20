using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartLevelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dart.db";

	private const string FILE = "f.飞镖玩法.xlsx";

	private const string TABLE = "DartLevel";

	private const string COMMAND = "select BinData from `DartLevel`";

	private const string KEY_PREFIX = "DartLevelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartLevelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dart.db"),
			("文件", "f.飞镖玩法.xlsx"),
			("表名", "DartLevel"),
			("语句", "select BinData from `DartLevel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dart.db", "select BinData from `DartLevel`");
	}

	public static IReadOnlyList<DartLevel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartLevel> readOnlyList = (IReadOnlyList<DartLevel>)ConfigCommon.GetConfig("DartLevelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartLevel> list = new List<DartLevel>();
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
			DartLevel rootAsDartLevel = DartLevel.GetRootAsDartLevel(new ByteBuffer(array));
			list.Add(rootAsDartLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartLevelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
