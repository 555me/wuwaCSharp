using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigServerLimitById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_serverlimit.db";

	private const string FILE = "f.服务器限制.xlsx";

	private const string TABLE = "ServerLimit";

	private const string COMMAND = "select BinData from `ServerLimit` where Id=?";

	private const string KEY_PREFIX = "ServerLimitById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigServerLimitById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_serverlimit.db"),
			("文件", "f.服务器限制.xlsx"),
			("表名", "ServerLimit"),
			("语句", "select BinData from `ServerLimit` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_serverlimit.db", "select BinData from `ServerLimit` where Id=?");
	}

	public static ServerLimit? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("ServerLimitById#" + p0Id);
			if (configBuffer != null)
			{
				return ServerLimit.GetRootAsServerLimit(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ServerLimit rootAsServerLimit = ServerLimit.GetRootAsServerLimit(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("ServerLimitById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsServerLimit;
	}
}
