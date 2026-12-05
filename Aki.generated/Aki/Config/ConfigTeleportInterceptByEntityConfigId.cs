using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTeleportInterceptByEntityConfigId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "TeleportIntercept";

	private const string COMMAND = "select BinData from `TeleportIntercept` where EntityConfigId = ?";

	private const string KEY_PREFIX = "TeleportInterceptByEntityConfigId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTeleportInterceptByEntityConfigId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "TeleportIntercept"),
			("语句", "select BinData from `TeleportIntercept` where EntityConfigId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `TeleportIntercept` where EntityConfigId = ?");
	}

	public static IReadOnlyList<TeleportIntercept>? GetConfigList(int p0EntityConfigId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TeleportIntercept> readOnlyList = (IReadOnlyList<TeleportIntercept>)ConfigCommon.GetConfig($"{"TeleportInterceptByEntityConfigId"}#{p0EntityConfigId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EntityConfigId", (object)p0EntityConfigId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EntityConfigId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TeleportIntercept> list = new List<TeleportIntercept>();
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
			TeleportIntercept rootAsTeleportIntercept = TeleportIntercept.GetRootAsTeleportIntercept(new ByteBuffer(array));
			list.Add(rootAsTeleportIntercept);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TeleportInterceptByEntityConfigId"}#{p0EntityConfigId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
