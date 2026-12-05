using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotionBySkinId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motion.db";

	private const string FILE = "d.动作.xlsx";

	private const string TABLE = "Motion";

	private const string COMMAND = "select BinData from `Motion` where SkinId=?";

	private const string KEY_PREFIX = "MotionBySkinId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotionBySkinId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motion.db"),
			("文件", "d.动作.xlsx"),
			("表名", "Motion"),
			("语句", "select BinData from `Motion` where SkinId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motion.db", "select BinData from `Motion` where SkinId=?");
	}

	public static IReadOnlyList<Motion>? GetConfigList(int p0SkinId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Motion> readOnlyList = (IReadOnlyList<Motion>)ConfigCommon.GetConfig($"{"MotionBySkinId"}#{p0SkinId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SkinId", (object)p0SkinId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0SkinId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<Motion> list = new List<Motion>();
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
			Motion rootAsMotion = Motion.GetRootAsMotion(new ByteBuffer(array));
			list.Add(rootAsMotion);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MotionBySkinId"}#{p0SkinId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
