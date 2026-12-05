using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLordGymEntranceSetAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_lordgym.db";

	private const string FILE = "l.领主道馆.xlsx";

	private const string TABLE = "LordGymEntranceSet";

	private const string COMMAND = "select BinData from `LordGymEntranceSet`";

	private const string KEY_PREFIX = "LordGymEntranceSetAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLordGymEntranceSetAll()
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
			("表名", "LordGymEntranceSet"),
			("语句", "select BinData from `LordGymEntranceSet`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_lordgym.db", "select BinData from `LordGymEntranceSet`");
	}

	public static IReadOnlyList<LordGymEntranceSet>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LordGymEntranceSet> readOnlyList = (IReadOnlyList<LordGymEntranceSet>)ConfigCommon.GetConfig("LordGymEntranceSetAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LordGymEntranceSet> list = new List<LordGymEntranceSet>();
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
			LordGymEntranceSet rootAsLordGymEntranceSet = LordGymEntranceSet.GetRootAsLordGymEntranceSet(new ByteBuffer(array));
			list.Add(rootAsLordGymEntranceSet);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LordGymEntranceSetAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
