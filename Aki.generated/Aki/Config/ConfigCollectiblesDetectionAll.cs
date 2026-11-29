using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCollectiblesDetectionAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_systemtracking.db";

	private const string FILE = "x.系统追踪.xlsx";

	private const string TABLE = "CollectiblesDetection";

	private const string COMMAND = "select BinData from `CollectiblesDetection`";

	private const string KEY_PREFIX = "CollectiblesDetectionAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCollectiblesDetectionAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_systemtracking.db"),
			("文件", "x.系统追踪.xlsx"),
			("表名", "CollectiblesDetection"),
			("语句", "select BinData from `CollectiblesDetection`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_systemtracking.db", "select BinData from `CollectiblesDetection`");
	}

	public static IReadOnlyList<CollectiblesDetection>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CollectiblesDetection> readOnlyList = (IReadOnlyList<CollectiblesDetection>)ConfigCommon.GetConfig("CollectiblesDetectionAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CollectiblesDetection> list = new List<CollectiblesDetection>();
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
			CollectiblesDetection rootAsCollectiblesDetection = CollectiblesDetection.GetRootAsCollectiblesDetection(new ByteBuffer(array));
			list.Add(rootAsCollectiblesDetection);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CollectiblesDetectionAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
