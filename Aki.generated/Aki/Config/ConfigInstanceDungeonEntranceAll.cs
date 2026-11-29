using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInstanceDungeonEntranceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_instance_dungeon.db";

	private const string FILE = "f.副本.xlsx";

	private const string TABLE = "InstanceDungeonEntrance";

	private const string COMMAND = "select BinData from `InstanceDungeonEntrance`";

	private const string KEY_PREFIX = "InstanceDungeonEntranceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInstanceDungeonEntranceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_instance_dungeon.db"),
			("文件", "f.副本.xlsx"),
			("表名", "InstanceDungeonEntrance"),
			("语句", "select BinData from `InstanceDungeonEntrance`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_instance_dungeon.db", "select BinData from `InstanceDungeonEntrance`");
	}

	public static IReadOnlyList<InstanceDungeonEntrance>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InstanceDungeonEntrance> readOnlyList = (IReadOnlyList<InstanceDungeonEntrance>)ConfigCommon.GetConfig("InstanceDungeonEntranceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InstanceDungeonEntrance> list = new List<InstanceDungeonEntrance>();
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
			InstanceDungeonEntrance rootAsInstanceDungeonEntrance = InstanceDungeonEntrance.GetRootAsInstanceDungeonEntrance(new ByteBuffer(array));
			list.Add(rootAsInstanceDungeonEntrance);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InstanceDungeonEntranceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
