using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBattlePassUnlockPopByBattlePassTypeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_battle_pass.db";

	private const string FILE = "z.战令.xlsx";

	private const string TABLE = "BattlePassUnlockPop";

	private const string COMMAND = "select BinData from `BattlePassUnlockPop` where TpyeID=?";

	private const string KEY_PREFIX = "BattlePassUnlockPopByBattlePassTypeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBattlePassUnlockPopByBattlePassTypeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_battle_pass.db"),
			("文件", "z.战令.xlsx"),
			("表名", "BattlePassUnlockPop"),
			("语句", "select BinData from `BattlePassUnlockPop` where TpyeID=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_battle_pass.db", "select BinData from `BattlePassUnlockPop` where TpyeID=?");
	}

	public static BattlePassUnlockPop? GetConfig(int p0TpyeID, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"BattlePassUnlockPopByBattlePassTypeId"}#{p0TpyeID}");
			if (configBuffer != null)
			{
				return BattlePassUnlockPop.GetRootAsBattlePassUnlockPop(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TpyeID", (object)p0TpyeID));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TpyeID, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BattlePassUnlockPop rootAsBattlePassUnlockPop = BattlePassUnlockPop.GetRootAsBattlePassUnlockPop(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"BattlePassUnlockPopByBattlePassTypeId"}#{p0TpyeID}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBattlePassUnlockPop;
	}
}
