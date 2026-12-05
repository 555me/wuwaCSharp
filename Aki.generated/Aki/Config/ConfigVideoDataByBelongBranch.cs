using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVideoDataByBelongBranch : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cgvedio.db";

	private const string FILE = "g.过场cg.xlsx";

	private const string TABLE = "VideoData";

	private const string COMMAND = "select BinData from `VideoData` where BelongBranch=?";

	private const string KEY_PREFIX = "VideoDataByBelongBranch";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVideoDataByBelongBranch()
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
			("语句", "select BinData from `VideoData` where BelongBranch=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cgvedio.db", "select BinData from `VideoData` where BelongBranch=?");
	}

	public static IReadOnlyList<VideoData>? GetConfigList(int p0BelongBranch, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<VideoData> readOnlyList = (IReadOnlyList<VideoData>)ConfigCommon.GetConfig($"{"VideoDataByBelongBranch"}#{p0BelongBranch}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BelongBranch", (object)p0BelongBranch));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BelongBranch, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<VideoData> list = new List<VideoData>();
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
			VideoData rootAsVideoData = VideoData.GetRootAsVideoData(new ByteBuffer(array));
			list.Add(rootAsVideoData);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"VideoDataByBelongBranch"}#{p0BelongBranch}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
