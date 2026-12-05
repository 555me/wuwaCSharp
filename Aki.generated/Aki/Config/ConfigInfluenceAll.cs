using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfluenceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_influence.db";

	private const string FILE = "s.势力.xlsx";

	private const string TABLE = "Influence";

	private const string COMMAND = "select BinData from `Influence`";

	private const string KEY_PREFIX = "InfluenceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfluenceAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_influence.db"),
			("文件", "s.势力.xlsx"),
			("表名", "Influence"),
			("语句", "select BinData from `Influence`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_influence.db", "select BinData from `Influence`");
	}

	public static IReadOnlyList<Influence>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Influence> readOnlyList = (IReadOnlyList<Influence>)ConfigCommon.GetConfig("InfluenceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Influence> list = new List<Influence>();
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
			Influence rootAsInfluence = Influence.GetRootAsInfluence(new ByteBuffer(array));
			list.Add(rootAsInfluence);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InfluenceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
