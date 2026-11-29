using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueWeeklyRoomPoolAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklyrogue.db";

	private const string FILE = "r.肉鸽周常.xlsx";

	private const string TABLE = "RogueWeeklyRoomPool";

	private const string COMMAND = "select BinData from `RogueWeeklyRoomPool`";

	private const string KEY_PREFIX = "RogueWeeklyRoomPoolAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueWeeklyRoomPoolAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_weeklyrogue.db"),
			("文件", "r.肉鸽周常.xlsx"),
			("表名", "RogueWeeklyRoomPool"),
			("语句", "select BinData from `RogueWeeklyRoomPool`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklyrogue.db", "select BinData from `RogueWeeklyRoomPool`");
	}

	public static IReadOnlyList<RogueWeeklyRoomPool>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueWeeklyRoomPool> readOnlyList = (IReadOnlyList<RogueWeeklyRoomPool>)ConfigCommon.GetConfig("RogueWeeklyRoomPoolAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueWeeklyRoomPool> list = new List<RogueWeeklyRoomPool>();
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
			RogueWeeklyRoomPool rootAsRogueWeeklyRoomPool = RogueWeeklyRoomPool.GetRootAsRogueWeeklyRoomPool(new ByteBuffer(array));
			list.Add(rootAsRogueWeeklyRoomPool);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueWeeklyRoomPoolAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
