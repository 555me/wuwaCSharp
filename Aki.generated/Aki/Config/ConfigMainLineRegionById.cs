using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainLineRegionById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mainlineprogress.db";

	private const string FILE = "z.主线进度系统.xlsx";

	private const string TABLE = "MainLineRegion";

	private const string COMMAND = "select BinData from `MainLineRegion` where Id=?";

	private const string KEY_PREFIX = "MainLineRegionById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainLineRegionById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mainlineprogress.db"),
			("文件", "z.主线进度系统.xlsx"),
			("表名", "MainLineRegion"),
			("语句", "select BinData from `MainLineRegion` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mainlineprogress.db", "select BinData from `MainLineRegion` where Id=?");
	}

	public static MainLineRegion? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MainLineRegionById"}#{p0Id}");
			if (configBuffer != null)
			{
				return MainLineRegion.GetRootAsMainLineRegion(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MainLineRegion rootAsMainLineRegion = MainLineRegion.GetRootAsMainLineRegion(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MainLineRegionById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMainLineRegion;
	}
}
