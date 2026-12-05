using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorFightMainLevelByLevelId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorfight.db";

	private const string FILE = "m.摩托战斗_局内.xlsx";

	private const string TABLE = "MotorFightMainLevel";

	private const string COMMAND = "select BinData from `MotorFightMainLevel` where LevelId=?";

	private const string KEY_PREFIX = "MotorFightMainLevelByLevelId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorFightMainLevelByLevelId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorfight.db"),
			("文件", "m.摩托战斗_局内.xlsx"),
			("表名", "MotorFightMainLevel"),
			("语句", "select BinData from `MotorFightMainLevel` where LevelId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorfight.db", "select BinData from `MotorFightMainLevel` where LevelId=?");
	}

	public static MotorFightMainLevel? GetConfig(int p0LevelId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorFightMainLevelByLevelId"}#{p0LevelId}");
			if (configBuffer != null)
			{
				return MotorFightMainLevel.GetRootAsMotorFightMainLevel(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LevelId", (object)p0LevelId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LevelId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MotorFightMainLevel rootAsMotorFightMainLevel = MotorFightMainLevel.GetRootAsMotorFightMainLevel(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorFightMainLevelByLevelId"}#{p0LevelId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorFightMainLevel;
	}
}
