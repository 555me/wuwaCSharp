using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLevelPlayDataById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_levelplaydata.db";

	private const string FILE = "UniverseEditor/LevelPlay/玩法*";

	private const string TABLE = "LevelPlayData";

	private const string COMMAND = "select BinData from `LevelPlayData` where LevelPlayId=?";

	private const string KEY_PREFIX = "LevelPlayDataById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLevelPlayDataById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_levelplaydata.db"),
			("文件", "UniverseEditor/LevelPlay/玩法*"),
			("表名", "LevelPlayData"),
			("语句", "select BinData from `LevelPlayData` where LevelPlayId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_levelplaydata.db", "select BinData from `LevelPlayData` where LevelPlayId=?");
	}

	public static LevelPlayData? GetConfig(int p0LevelPlayId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"LevelPlayDataById"}#{p0LevelPlayId}");
			if (configBuffer != null)
			{
				return LevelPlayData.GetRootAsLevelPlayData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LevelPlayId", (object)p0LevelPlayId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LevelPlayId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		LevelPlayData rootAsLevelPlayData = LevelPlayData.GetRootAsLevelPlayData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"LevelPlayDataById"}#{p0LevelPlayId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsLevelPlayData;
	}
}
