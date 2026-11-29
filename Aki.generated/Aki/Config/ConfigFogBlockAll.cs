using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFogBlockAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mapfog.db";

	private const string FILE = "d.地图迷雾.xlsx";

	private const string TABLE = "FogBlock";

	private const string COMMAND = "select BinData from `FogBlock`";

	private const string KEY_PREFIX = "FogBlockAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFogBlockAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mapfog.db"),
			("文件", "d.地图迷雾.xlsx"),
			("表名", "FogBlock"),
			("语句", "select BinData from `FogBlock`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mapfog.db", "select BinData from `FogBlock`");
	}

	public static IReadOnlyList<FogBlock>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FogBlock> readOnlyList = (IReadOnlyList<FogBlock>)ConfigCommon.GetConfig("FogBlockAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FogBlock> list = new List<FogBlock>();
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
			FogBlock rootAsFogBlock = FogBlock.GetRootAsFogBlock(new ByteBuffer(array));
			list.Add(rootAsFogBlock);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FogBlockAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
