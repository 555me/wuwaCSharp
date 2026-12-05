using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPbDataPreloadByMapIdAndPbId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_pbdata_preload.db";

	private const string FILE = "Preload/PbDataPreload.csv";

	private const string TABLE = "PbDataPreload";

	private const string COMMAND = "select BinData from `PbDataPreload` where MapId=? AND PbDataId=?";

	private const string KEY_PREFIX = "PbDataPreloadByMapIdAndPbId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPbDataPreloadByMapIdAndPbId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_pbdata_preload.db"),
			("文件", "Preload/PbDataPreload.csv"),
			("表名", "PbDataPreload"),
			("语句", "select BinData from `PbDataPreload` where MapId=? AND PbDataId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_pbdata_preload.db", "select BinData from `PbDataPreload` where MapId=? AND PbDataId=?");
	}

	public static PbDataPreload? GetConfig(int p0MapId, int p1PbDataId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PbDataPreloadByMapIdAndPbId"}#{p0MapId}#{p1PbDataId}");
			if (configBuffer != null)
			{
				return PbDataPreload.GetRootAsPbDataPreload(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		((List<(string, object)>)(object)LogPair).Add(("PbDataId", (object)p1PbDataId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1PbDataId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PbDataPreload rootAsPbDataPreload = PbDataPreload.GetRootAsPbDataPreload(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PbDataPreloadByMapIdAndPbId"}#{p0MapId}#{p1PbDataId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPbDataPreload;
	}
}
