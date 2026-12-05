using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGachaRoleDevelopInsById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_gacharoledevelop.db";

	private const string FILE = "d.当期卡池角色养成推荐.xlsx";

	private const string TABLE = "GachaRoleDevelopIns";

	private const string COMMAND = "select BinData from `GachaRoleDevelopIns` where Id=?";

	private const string KEY_PREFIX = "GachaRoleDevelopInsById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGachaRoleDevelopInsById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_gacharoledevelop.db"),
			("文件", "d.当期卡池角色养成推荐.xlsx"),
			("表名", "GachaRoleDevelopIns"),
			("语句", "select BinData from `GachaRoleDevelopIns` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_gacharoledevelop.db", "select BinData from `GachaRoleDevelopIns` where Id=?");
	}

	public static GachaRoleDevelopIns? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"GachaRoleDevelopInsById"}#{p0Id}");
			if (configBuffer != null)
			{
				return GachaRoleDevelopIns.GetRootAsGachaRoleDevelopIns(configBuffer);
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
		GachaRoleDevelopIns rootAsGachaRoleDevelopIns = GachaRoleDevelopIns.GetRootAsGachaRoleDevelopIns(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"GachaRoleDevelopInsById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsGachaRoleDevelopIns;
	}
}
