using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDungeonPackInfoByDungeonId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dungeonpackinfo.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/DungeonPackInfo.csv";

	private const string TABLE = "DungeonPackInfo";

	private const string COMMAND = "select BinData from `DungeonPackInfo` where DungeonId=?";

	private const string KEY_PREFIX = "DungeonPackInfoByDungeonId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDungeonPackInfoByDungeonId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dungeonpackinfo.db"),
			("文件", "UniverseEditor/QuestRefMapBlockConfig/DungeonPackInfo.csv"),
			("表名", "DungeonPackInfo"),
			("语句", "select BinData from `DungeonPackInfo` where DungeonId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dungeonpackinfo.db", "select BinData from `DungeonPackInfo` where DungeonId=?");
	}

	public static DungeonPackInfo? GetConfig(int p0DungeonId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DungeonPackInfoByDungeonId"}#{p0DungeonId}");
			if (configBuffer != null)
			{
				return DungeonPackInfo.GetRootAsDungeonPackInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DungeonId", (object)p0DungeonId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DungeonId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DungeonPackInfo rootAsDungeonPackInfo = DungeonPackInfo.GetRootAsDungeonPackInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DungeonPackInfoByDungeonId"}#{p0DungeonId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDungeonPackInfo;
	}
}
