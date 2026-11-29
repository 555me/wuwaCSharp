using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDungeonDetectionByDungeonId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_adventure_detect.db";

	private const string FILE = "k.开拓探测.xlsx";

	private const string TABLE = "DungeonDetection";

	private const string COMMAND = "select BinData from `DungeonDetection` where DungeonId=?";

	private const string KEY_PREFIX = "DungeonDetectionByDungeonId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDungeonDetectionByDungeonId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_adventure_detect.db"),
			("文件", "k.开拓探测.xlsx"),
			("表名", "DungeonDetection"),
			("语句", "select BinData from `DungeonDetection` where DungeonId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_adventure_detect.db", "select BinData from `DungeonDetection` where DungeonId=?");
	}

	public static DungeonDetection? GetConfig(int p0DungeonId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DungeonDetectionByDungeonId"}#{p0DungeonId}");
			if (configBuffer != null)
			{
				return DungeonDetection.GetRootAsDungeonDetection(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DungeonId", (object)p0DungeonId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DungeonId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		DungeonDetection rootAsDungeonDetection = DungeonDetection.GetRootAsDungeonDetection(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DungeonDetectionByDungeonId"}#{p0DungeonId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDungeonDetection;
	}
}
