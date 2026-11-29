using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMapBorderByBorderIdAndMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_map.db";

	private const string FILE = "d.地图.xlsx";

	private const string TABLE = "MapBorder";

	private const string COMMAND = "select BinData from `MapBorder` where BorderId=? and MapId=?";

	private const string KEY_PREFIX = "MapBorderByBorderIdAndMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMapBorderByBorderIdAndMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_map.db"),
			("文件", "d.地图.xlsx"),
			("表名", "MapBorder"),
			("语句", "select BinData from `MapBorder` where BorderId=? and MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_map.db", "select BinData from `MapBorder` where BorderId=? and MapId=?");
	}

	public static MapBorder? GetConfig(int p0BorderId, int p1MapId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MapBorderByBorderIdAndMapId"}#{p0BorderId}#{p1MapId}");
			if (configBuffer != null)
			{
				return MapBorder.GetRootAsMapBorder(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BorderId", (object)p0BorderId));
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p1MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BorderId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1MapId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MapBorder rootAsMapBorder = MapBorder.GetRootAsMapBorder(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MapBorderByBorderIdAndMapId"}#{p0BorderId}#{p1MapId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMapBorder;
	}
}
