using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartItemAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dart.db";

	private const string FILE = "f.飞镖玩法.xlsx";

	private const string TABLE = "DartItem";

	private const string COMMAND = "select BinData from `DartItem`";

	private const string KEY_PREFIX = "DartItemAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartItemAll()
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
			("表名", "DartItem"),
			("语句", "select BinData from `DartItem`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dart.db", "select BinData from `DartItem`");
	}

	public static IReadOnlyList<DartItem>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartItem> readOnlyList = (IReadOnlyList<DartItem>)ConfigCommon.GetConfig("DartItemAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartItem> list = new List<DartItem>();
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
			DartItem rootAsDartItem = DartItem.GetRootAsDartItem(new ByteBuffer(array));
			list.Add(rootAsDartItem);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartItemAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
