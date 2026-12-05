using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrV2TreeBuildAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_villageinfr.db";

	private const string FILE = "j.基建V2.xlsx";

	private const string TABLE = "InfrV2TreeBuild";

	private const string COMMAND = "select BinData from `InfrV2TreeBuild`";

	private const string KEY_PREFIX = "InfrV2TreeBuildAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrV2TreeBuildAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_villageinfr.db"),
			("文件", "j.基建V2.xlsx"),
			("表名", "InfrV2TreeBuild"),
			("语句", "select BinData from `InfrV2TreeBuild`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_villageinfr.db", "select BinData from `InfrV2TreeBuild`");
	}

	public static IReadOnlyList<InfrV2TreeBuild>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InfrV2TreeBuild> readOnlyList = (IReadOnlyList<InfrV2TreeBuild>)ConfigCommon.GetConfig("InfrV2TreeBuildAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InfrV2TreeBuild> list = new List<InfrV2TreeBuild>();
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
			InfrV2TreeBuild rootAsInfrV2TreeBuild = InfrV2TreeBuild.GetRootAsInfrV2TreeBuild(new ByteBuffer(array));
			list.Add(rootAsInfrV2TreeBuild);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InfrV2TreeBuildAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
