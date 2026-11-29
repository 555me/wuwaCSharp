using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpringSignAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sprintsign.db";

	private const string FILE = "c.2.0春节签到.xlsx";

	private const string TABLE = "SpringSign";

	private const string COMMAND = "select BinData from `SpringSign`";

	private const string KEY_PREFIX = "SpringSignAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpringSignAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_sprintsign.db"),
			("文件", "c.2.0春节签到.xlsx"),
			("表名", "SpringSign"),
			("语句", "select BinData from `SpringSign`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sprintsign.db", "select BinData from `SpringSign`");
	}

	public static IReadOnlyList<SpringSign>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpringSign> readOnlyList = (IReadOnlyList<SpringSign>)ConfigCommon.GetConfig("SpringSignAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SpringSign> list = new List<SpringSign>();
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
			SpringSign rootAsSpringSign = SpringSign.GetRootAsSpringSign(new ByteBuffer(array));
			list.Add(rootAsSpringSign);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SpringSignAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
