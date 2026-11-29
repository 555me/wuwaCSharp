using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRogueTalentTreeDescById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rogue.db";

	private const string FILE = "r.肉鸽.xlsx";

	private const string TABLE = "RogueTalentTreeDesc";

	private const string COMMAND = "select BinData from `RogueTalentTreeDesc` where Id=?";

	private const string KEY_PREFIX = "RogueTalentTreeDescById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRogueTalentTreeDescById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rogue.db"),
			("文件", "r.肉鸽.xlsx"),
			("表名", "RogueTalentTreeDesc"),
			("语句", "select BinData from `RogueTalentTreeDesc` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rogue.db", "select BinData from `RogueTalentTreeDesc` where Id=?");
	}

	public static RogueTalentTreeDesc? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RogueTalentTreeDescById"}#{p0Id}");
			if (configBuffer != null)
			{
				return RogueTalentTreeDesc.GetRootAsRogueTalentTreeDesc(configBuffer);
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
		RogueTalentTreeDesc rootAsRogueTalentTreeDesc = RogueTalentTreeDesc.GetRootAsRogueTalentTreeDesc(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RogueTalentTreeDescById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRogueTalentTreeDesc;
	}
}
