using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLordGymEntranceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_lordgym.db";

	private const string FILE = "l.领主道馆.xlsx";

	private const string TABLE = "LordGymEntrance";

	private const string COMMAND = "select BinData from `LordGymEntrance`";

	private const string KEY_PREFIX = "LordGymEntranceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLordGymEntranceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_lordgym.db"),
			("文件", "l.领主道馆.xlsx"),
			("表名", "LordGymEntrance"),
			("语句", "select BinData from `LordGymEntrance`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_lordgym.db", "select BinData from `LordGymEntrance`");
	}

	public static IReadOnlyList<LordGymEntrance>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LordGymEntrance> readOnlyList = (IReadOnlyList<LordGymEntrance>)ConfigCommon.GetConfig("LordGymEntranceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LordGymEntrance> list = new List<LordGymEntrance>();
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
			LordGymEntrance rootAsLordGymEntrance = LordGymEntrance.GetRootAsLordGymEntrance(new ByteBuffer(array));
			list.Add(rootAsLordGymEntrance);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LordGymEntranceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
