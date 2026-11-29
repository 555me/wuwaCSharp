using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrAutoPilotCircleByMapId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建.xlsx";

	private const string TABLE = "InfrAutoPilotCircle";

	private const string COMMAND = "select BinData from `InfrAutoPilotCircle` where MapId=?";

	private const string KEY_PREFIX = "InfrAutoPilotCircleByMapId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrAutoPilotCircleByMapId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_infrastructure.db"),
			("文件", "j.基建.xlsx"),
			("表名", "InfrAutoPilotCircle"),
			("语句", "select BinData from `InfrAutoPilotCircle` where MapId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrAutoPilotCircle` where MapId=?");
	}

	public static IReadOnlyList<InfrAutoPilotCircle>? GetConfigList(int p0MapId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InfrAutoPilotCircle> readOnlyList = (IReadOnlyList<InfrAutoPilotCircle>)ConfigCommon.GetConfig($"{"InfrAutoPilotCircleByMapId"}#{p0MapId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("MapId", (object)p0MapId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0MapId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<InfrAutoPilotCircle> list = new List<InfrAutoPilotCircle>();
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
			InfrAutoPilotCircle rootAsInfrAutoPilotCircle = InfrAutoPilotCircle.GetRootAsInfrAutoPilotCircle(new ByteBuffer(array));
			list.Add(rootAsInfrAutoPilotCircle);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"InfrAutoPilotCircleByMapId"}#{p0MapId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
