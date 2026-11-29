using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleLevelConsumeByConsumeGroupIdAndLevel : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_role_level.db";

	private const string FILE = "j.角色升级突破.xlsx";

	private const string TABLE = "RoleLevelConsume";

	private const string COMMAND = "select BinData from `RoleLevelConsume` where ConsumeGroupId=? AND Level=?";

	private const string KEY_PREFIX = "RoleLevelConsumeByConsumeGroupIdAndLevel";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleLevelConsumeByConsumeGroupIdAndLevel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_role_level.db"),
			("文件", "j.角色升级突破.xlsx"),
			("表名", "RoleLevelConsume"),
			("语句", "select BinData from `RoleLevelConsume` where ConsumeGroupId=? AND Level=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_role_level.db", "select BinData from `RoleLevelConsume` where ConsumeGroupId=? AND Level=?");
	}

	public static RoleLevelConsume? GetConfig(int p0ConsumeGroupId, int p1Level, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleLevelConsumeByConsumeGroupIdAndLevel"}#{p0ConsumeGroupId}#{p1Level}");
			if (configBuffer != null)
			{
				return RoleLevelConsume.GetRootAsRoleLevelConsume(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ConsumeGroupId", (object)p0ConsumeGroupId));
		((List<(string, object)>)(object)LogPair).Add(("Level", (object)p1Level));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ConsumeGroupId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Level, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleLevelConsume rootAsRoleLevelConsume = RoleLevelConsume.GetRootAsRoleLevelConsume(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleLevelConsumeByConsumeGroupIdAndLevel"}#{p0ConsumeGroupId}#{p1Level}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleLevelConsume;
	}
}
