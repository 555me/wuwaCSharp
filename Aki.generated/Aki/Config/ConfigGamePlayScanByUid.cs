using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGamePlayScanByUid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_levelgameplay.db";

	private const string FILE = "g.关卡玩法数据.xlsx";

	private const string TABLE = "GamePlayScan";

	private const string COMMAND = "select BinData from `GamePlayScan` where UID=?";

	private const string KEY_PREFIX = "GamePlayScanByUid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGamePlayScanByUid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_levelgameplay.db"),
			("文件", "g.关卡玩法数据.xlsx"),
			("表名", "GamePlayScan"),
			("语句", "select BinData from `GamePlayScan` where UID=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_levelgameplay.db", "select BinData from `GamePlayScan` where UID=?");
	}

	public static GamePlayScan? GetConfig(int p0UId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GamePlayScanByUid"}#{p0UId}");
			if (configBuffer != null)
			{
				return GamePlayScan.GetRootAsGamePlayScan(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("UId", (object)p0UId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0UId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		GamePlayScan rootAsGamePlayScan = GamePlayScan.GetRootAsGamePlayScan(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GamePlayScanByUid"}#{p0UId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGamePlayScan;
	}
}
