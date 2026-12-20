using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartModeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dart.db";

	private const string FILE = "f.飞镖玩法.xlsx";

	private const string TABLE = "DartMode";

	private const string COMMAND = "select BinData from `DartMode`";

	private const string KEY_PREFIX = "DartModeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartModeAll()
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
			("表名", "DartMode"),
			("语句", "select BinData from `DartMode`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dart.db", "select BinData from `DartMode`");
	}

	public static IReadOnlyList<DartMode>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartMode> readOnlyList = (IReadOnlyList<DartMode>)ConfigCommon.GetConfig("DartModeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartMode> list = new List<DartMode>();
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
			DartMode rootAsDartMode = DartMode.GetRootAsDartMode(new ByteBuffer(array));
			list.Add(rootAsDartMode);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartModeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
