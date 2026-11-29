using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFavorRoleInfoByRoleId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_favor.db";

	private const string FILE = "h.好感度.xlsx";

	private const string TABLE = "FavorRoleInfo";

	private const string COMMAND = "select BinData from `FavorRoleInfo` where RoleId=?";

	private const string KEY_PREFIX = "FavorRoleInfoByRoleId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFavorRoleInfoByRoleId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_favor.db"),
			("文件", "h.好感度.xlsx"),
			("表名", "FavorRoleInfo"),
			("语句", "select BinData from `FavorRoleInfo` where RoleId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_favor.db", "select BinData from `FavorRoleInfo` where RoleId=?");
	}

	public static FavorRoleInfo? GetConfig(int p0RoleId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"FavorRoleInfoByRoleId"}#{p0RoleId}");
			if (configBuffer != null)
			{
				return FavorRoleInfo.GetRootAsFavorRoleInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		FavorRoleInfo rootAsFavorRoleInfo = FavorRoleInfo.GetRootAsFavorRoleInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"FavorRoleInfoByRoleId"}#{p0RoleId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsFavorRoleInfo;
	}
}
