using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorParkourByActivityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorparkour.db";

	private const string FILE = "m.摩托跑酷.xlsx";

	private const string TABLE = "MotorParkour";

	private const string COMMAND = "select BinData from `MotorParkour` where ActivityId=?";

	private const string KEY_PREFIX = "MotorParkourByActivityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorParkourByActivityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorparkour.db"),
			("文件", "m.摩托跑酷.xlsx"),
			("表名", "MotorParkour"),
			("语句", "select BinData from `MotorParkour` where ActivityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorparkour.db", "select BinData from `MotorParkour` where ActivityId=?");
	}

	public static IReadOnlyList<MotorParkour>? GetConfigList(int p0ActivityId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorParkour> readOnlyList = (IReadOnlyList<MotorParkour>)ConfigCommon.GetConfig($"{"MotorParkourByActivityId"}#{p0ActivityId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActivityId", (object)p0ActivityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ActivityId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MotorParkour> list = new List<MotorParkour>();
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
			MotorParkour rootAsMotorParkour = MotorParkour.GetRootAsMotorParkour(new ByteBuffer(array));
			list.Add(rootAsMotorParkour);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MotorParkourByActivityId"}#{p0ActivityId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
