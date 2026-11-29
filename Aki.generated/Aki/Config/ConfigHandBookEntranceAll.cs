using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHandBookEntranceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook_entrance.db";

	private const string FILE = "t.图鉴入口.xlsx";

	private const string TABLE = "HandBookEntrance";

	private const string COMMAND = "select BinData from `HandBookEntrance`";

	private const string KEY_PREFIX = "HandBookEntranceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHandBookEntranceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_handbook_entrance.db"),
			("文件", "t.图鉴入口.xlsx"),
			("表名", "HandBookEntrance"),
			("语句", "select BinData from `HandBookEntrance`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook_entrance.db", "select BinData from `HandBookEntrance`");
	}

	public static IReadOnlyList<HandBookEntrance>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HandBookEntrance> readOnlyList = (IReadOnlyList<HandBookEntrance>)ConfigCommon.GetConfig("HandBookEntranceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<HandBookEntrance> list = new List<HandBookEntrance>();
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
			HandBookEntrance rootAsHandBookEntrance = HandBookEntrance.GetRootAsHandBookEntrance(new ByteBuffer(array));
			list.Add(rootAsHandBookEntrance);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("HandBookEntranceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
