using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrapDefenseBdBuffByLevelAndGroup : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trapdefense.db";

	private const string FILE = "x.陷阱塔防活动_增益.xlsx";

	private const string TABLE = "TrapDefenseBdBuff";

	private const string COMMAND = "select BinData from `TrapDefenseBdBuff` where Level=? And GroupId=?";

	private const string KEY_PREFIX = "TrapDefenseBdBuffByLevelAndGroup";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrapDefenseBdBuffByLevelAndGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trapdefense.db"),
			("文件", "x.陷阱塔防活动_增益.xlsx"),
			("表名", "TrapDefenseBdBuff"),
			("语句", "select BinData from `TrapDefenseBdBuff` where Level=? And GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trapdefense.db", "select BinData from `TrapDefenseBdBuff` where Level=? And GroupId=?");
	}

	public static TrapDefenseBdBuff? GetConfig(int p0Level, int p1GroupId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TrapDefenseBdBuffByLevelAndGroup"}#{p0Level}#{p1GroupId}");
			if (configBuffer != null)
			{
				return TrapDefenseBdBuff.GetRootAsTrapDefenseBdBuff(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p0Level));
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p1GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Level, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1GroupId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TrapDefenseBdBuff rootAsTrapDefenseBdBuff = TrapDefenseBdBuff.GetRootAsTrapDefenseBdBuff(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TrapDefenseBdBuffByLevelAndGroup"}#{p0Level}#{p1GroupId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTrapDefenseBdBuff;
	}
}
