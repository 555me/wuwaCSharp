using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpringResourceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sprintsign.db";

	private const string FILE = "c.2.0春节签到.xlsx";

	private const string TABLE = "SpringResource";

	private const string COMMAND = "select BinData from `SpringResource`";

	private const string KEY_PREFIX = "SpringResourceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpringResourceAll()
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
			("表名", "SpringResource"),
			("语句", "select BinData from `SpringResource`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sprintsign.db", "select BinData from `SpringResource`");
	}

	public static IReadOnlyList<SpringResource>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpringResource> readOnlyList = (IReadOnlyList<SpringResource>)ConfigCommon.GetConfig("SpringResourceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SpringResource> list = new List<SpringResource>();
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
			SpringResource rootAsSpringResource = SpringResource.GetRootAsSpringResource(new ByteBuffer(array));
			list.Add(rootAsSpringResource);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SpringResourceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
