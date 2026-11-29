using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorParkourRecordAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorparkour.db";

	private const string FILE = "m.摩托跑酷.xlsx";

	private const string TABLE = "MotorParkourRecord";

	private const string COMMAND = "select BinData from `MotorParkourRecord`";

	private const string KEY_PREFIX = "MotorParkourRecordAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorParkourRecordAll()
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
			("表名", "MotorParkourRecord"),
			("语句", "select BinData from `MotorParkourRecord`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorparkour.db", "select BinData from `MotorParkourRecord`");
	}

	public static IReadOnlyList<MotorParkourRecord>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorParkourRecord> readOnlyList = (IReadOnlyList<MotorParkourRecord>)ConfigCommon.GetConfig("MotorParkourRecordAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MotorParkourRecord> list = new List<MotorParkourRecord>();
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
			MotorParkourRecord rootAsMotorParkourRecord = MotorParkourRecord.GetRootAsMotorParkourRecord(new ByteBuffer(array));
			list.Add(rootAsMotorParkourRecord);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MotorParkourRecordAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
