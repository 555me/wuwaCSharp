using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomBattleFourCTaskByCardId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantombattle.db";

	private const string FILE = "s.声骸大作战战斗.xlsx";

	private const string TABLE = "PhantomBattleFourCTask";

	private const string COMMAND = "select BinData from `PhantomBattleFourCTask` where CardId=?";

	private const string KEY_PREFIX = "PhantomBattleFourCTaskByCardId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomBattleFourCTaskByCardId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantombattle.db"),
			("文件", "s.声骸大作战战斗.xlsx"),
			("表名", "PhantomBattleFourCTask"),
			("语句", "select BinData from `PhantomBattleFourCTask` where CardId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantombattle.db", "select BinData from `PhantomBattleFourCTask` where CardId=?");
	}

	public static PhantomBattleFourCTask? GetConfig(int p0CardId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhantomBattleFourCTaskByCardId"}#{p0CardId}");
			if (configBuffer != null)
			{
				return PhantomBattleFourCTask.GetRootAsPhantomBattleFourCTask(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CardId", (object)p0CardId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CardId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhantomBattleFourCTask rootAsPhantomBattleFourCTask = PhantomBattleFourCTask.GetRootAsPhantomBattleFourCTask(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhantomBattleFourCTaskByCardId"}#{p0CardId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhantomBattleFourCTask;
	}
}
