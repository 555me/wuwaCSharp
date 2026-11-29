using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCatchSignalDifficultyById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_catchsignaldifficulty.db";

	private const string FILE = "k.可视化编辑/c.Csv/m.捕获信号玩法难度/*.csv*";

	private const string TABLE = "CatchSignalDifficulty";

	private const string COMMAND = "select BinData from `CatchSignalDifficulty` where Id=?";

	private const string KEY_PREFIX = "CatchSignalDifficultyById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCatchSignalDifficultyById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_catchsignaldifficulty.db"),
			("文件", "k.可视化编辑/c.Csv/m.捕获信号玩法难度/*.csv*"),
			("表名", "CatchSignalDifficulty"),
			("语句", "select BinData from `CatchSignalDifficulty` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_catchsignaldifficulty.db", "select BinData from `CatchSignalDifficulty` where Id=?");
	}

	public static CatchSignalDifficulty? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CatchSignalDifficultyById"}#{p0Id}");
			if (configBuffer != null)
			{
				return CatchSignalDifficulty.GetRootAsCatchSignalDifficulty(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		CatchSignalDifficulty rootAsCatchSignalDifficulty = CatchSignalDifficulty.GetRootAsCatchSignalDifficulty(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CatchSignalDifficultyById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCatchSignalDifficulty;
	}
}
