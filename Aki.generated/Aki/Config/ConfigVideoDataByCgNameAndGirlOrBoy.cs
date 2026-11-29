using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVideoDataByCgNameAndGirlOrBoy : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cgvedio.db";

	private const string FILE = "g.过场cg.xlsx";

	private const string TABLE = "VideoData";

	private const string COMMAND = "select BinData from `VideoData` where CgName=? AND GirlOrBoy=?";

	private const string KEY_PREFIX = "VideoDataByCgNameAndGirlOrBoy";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVideoDataByCgNameAndGirlOrBoy()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_cgvedio.db"),
			("文件", "g.过场cg.xlsx"),
			("表名", "VideoData"),
			("语句", "select BinData from `VideoData` where CgName=? AND GirlOrBoy=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cgvedio.db", "select BinData from `VideoData` where CgName=? AND GirlOrBoy=?");
	}

	public static VideoData? GetConfig(string p0CgName, int p1GirlOrBoy, bool useCache = true)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"VideoDataByCgNameAndGirlOrBoy"}#{p0CgName}#{p1GirlOrBoy}");
			if (configBuffer != null)
			{
				return VideoData.GetRootAsVideoData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CgName", (object)p0CgName));
		((List<(string, object)>)(object)LogPair).Add(("GirlOrBoy", (object)p1GirlOrBoy));
		if (!ConfigCommon.BindString(HandleId, 1, p0CgName, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GirlOrBoy, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		VideoData rootAsVideoData = VideoData.GetRootAsVideoData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"VideoDataByCgNameAndGirlOrBoy"}#{p0CgName}#{p1GirlOrBoy}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsVideoData;
	}
}
