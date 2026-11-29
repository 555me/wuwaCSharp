using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigServerLimitAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_serverlimit.db";

	private const string FILE = "f.服务器限制.xlsx";

	private const string TABLE = "ServerLimit";

	private const string COMMAND = "select BinData from `ServerLimit`";

	private const string KEY_PREFIX = "ServerLimitAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigServerLimitAll()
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
			("语句", "select BinData from `ServerLimit`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_serverlimit.db", "select BinData from `ServerLimit`");
	}

	public static IReadOnlyList<ServerLimit>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ServerLimit> readOnlyList = (IReadOnlyList<ServerLimit>)ConfigCommon.GetConfig("ServerLimitAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ServerLimit> list = new List<ServerLimit>();
		while (ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) == 1)
		{
			byte[] array = null;
			bool flag;
			(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
			if (!flag)
			{
				ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
				return null;
			}
			ServerLimit rootAsServerLimit = ServerLimit.GetRootAsServerLimit(new ByteBuffer(array));
			list.Add(rootAsServerLimit);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ServerLimitAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
