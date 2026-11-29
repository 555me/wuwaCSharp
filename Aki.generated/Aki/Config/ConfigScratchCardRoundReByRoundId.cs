using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigScratchCardRoundReByRoundId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_scratchcard.db";

	private const string FILE = "g.刮刮乐.xlsx";

	private const string TABLE = "ScratchCardRoundRe";

	private const string COMMAND = "select BinData from `ScratchCardRoundRe` where RoundId=?";

	private const string KEY_PREFIX = "ScratchCardRoundReByRoundId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigScratchCardRoundReByRoundId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_scratchcard.db"),
			("文件", "g.刮刮乐.xlsx"),
			("表名", "ScratchCardRoundRe"),
			("语句", "select BinData from `ScratchCardRoundRe` where RoundId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_scratchcard.db", "select BinData from `ScratchCardRoundRe` where RoundId=?");
	}

	public static ScratchCardRoundRe? GetConfig(int p0RoundId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ScratchCardRoundReByRoundId"}#{p0RoundId}");
			if (configBuffer != null)
			{
				return ScratchCardRoundRe.GetRootAsScratchCardRoundRe(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoundId", (object)p0RoundId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoundId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ScratchCardRoundRe rootAsScratchCardRoundRe = ScratchCardRoundRe.GetRootAsScratchCardRoundRe(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ScratchCardRoundReByRoundId"}#{p0RoundId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsScratchCardRoundRe;
	}
}
