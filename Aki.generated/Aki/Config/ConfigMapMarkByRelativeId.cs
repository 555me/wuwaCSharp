using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapMarkByRelativeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map_mark.db";

	private const string FILE = "d.地图标记.xlsx";

	private const string TABLE = "MapMark";

	private const string COMMAND = "select BinData from `MapMark` where RelativeId=? and MapId=?";

	private const string KEY_PREFIX = "MapMarkByRelativeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapMarkByRelativeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_map_mark.db"),
			("文件", "d.地图标记.xlsx"),
			("表名", "MapMark"),
			("语句", "select BinData from `MapMark` where RelativeId=? and MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map_mark.db", "select BinData from `MapMark` where RelativeId=? and MapId=?");
	}

	public static MapMark? GetConfig(int p0RelativeId, int p1MapId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MapMarkByRelativeId"}#{p0RelativeId}#{p1MapId}");
			if (configBuffer != null)
			{
				return MapMark.GetRootAsMapMark(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RelativeId", (object)p0RelativeId));
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p1MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RelativeId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1MapId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		MapMark rootAsMapMark = MapMark.GetRootAsMapMark(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MapMarkByRelativeId"}#{p0RelativeId}#{p1MapId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMapMark;
	}
}
