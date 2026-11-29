using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigVideoCaptionByCgName : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cgvedio.db";

	private const string FILE = "g.过场cg.xlsx";

	private const string TABLE = "VideoCaption";

	private const string COMMAND = "select BinData from `VideoCaption` where CgName=?";

	private const string KEY_PREFIX = "VideoCaptionByCgName";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigVideoCaptionByCgName()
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
			("表名", "VideoCaption"),
			("语句", "select BinData from `VideoCaption` where CgName=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cgvedio.db", "select BinData from `VideoCaption` where CgName=?");
	}

	public static IReadOnlyList<VideoCaption>? GetConfigList(string p0CgName, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<VideoCaption> readOnlyList = (IReadOnlyList<VideoCaption>)ConfigCommon.GetConfig("VideoCaptionByCgName#" + p0CgName);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CgName", (object)p0CgName));
		if (!ConfigCommon.BindString(HandleId, 1, p0CgName, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<VideoCaption> list = new List<VideoCaption>();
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
			VideoCaption rootAsVideoCaption = VideoCaption.GetRootAsVideoCaption(new ByteBuffer(array));
			list.Add(rootAsVideoCaption);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("VideoCaptionByCgName#" + p0CgName, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
