using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueWeeklyRoomTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_weeklyrogue.db";

	private const string FILE = "r.肉鸽周常.xlsx";

	private const string TABLE = "RogueWeeklyRoomType";

	private const string COMMAND = "select BinData from `RogueWeeklyRoomType`";

	private const string KEY_PREFIX = "RogueWeeklyRoomTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueWeeklyRoomTypeAll()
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
			("表名", "RogueWeeklyRoomType"),
			("语句", "select BinData from `RogueWeeklyRoomType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_weeklyrogue.db", "select BinData from `RogueWeeklyRoomType`");
	}

	public static IReadOnlyList<RogueWeeklyRoomType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RogueWeeklyRoomType> readOnlyList = (IReadOnlyList<RogueWeeklyRoomType>)ConfigCommon.GetConfig("RogueWeeklyRoomTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RogueWeeklyRoomType> list = new List<RogueWeeklyRoomType>();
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
			RogueWeeklyRoomType rootAsRogueWeeklyRoomType = RogueWeeklyRoomType.GetRootAsRogueWeeklyRoomType(new ByteBuffer(array));
			list.Add(rootAsRogueWeeklyRoomType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RogueWeeklyRoomTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
