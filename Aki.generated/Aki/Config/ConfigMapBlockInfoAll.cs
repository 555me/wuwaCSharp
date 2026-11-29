using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapBlockInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "MapBlockInfo";

	private const string COMMAND = "select BinData from `MapBlockInfo`";

	private const string KEY_PREFIX = "MapBlockInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapBlockInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "MapBlockInfo"),
			("语句", "select BinData from `MapBlockInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `MapBlockInfo`");
	}

	public static IReadOnlyList<MapBlockInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MapBlockInfo> readOnlyList = (IReadOnlyList<MapBlockInfo>)ConfigCommon.GetConfig("MapBlockInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MapBlockInfo> list = new List<MapBlockInfo>();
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
			MapBlockInfo rootAsMapBlockInfo = MapBlockInfo.GetRootAsMapBlockInfo(new ByteBuffer(array));
			list.Add(rootAsMapBlockInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MapBlockInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
