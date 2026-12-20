using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWanderingTrailsBGroupByZoneId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wanderingtrails.db";

	private const string FILE = "p.漂泊行迹.xlsx";

	private const string TABLE = "WanderingTrailsBGroup";

	private const string COMMAND = "select BinData from `WanderingTrailsBGroup` where ZoneId=?";

	private const string KEY_PREFIX = "WanderingTrailsBGroupByZoneId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWanderingTrailsBGroupByZoneId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wanderingtrails.db"),
			("文件", "p.漂泊行迹.xlsx"),
			("表名", "WanderingTrailsBGroup"),
			("语句", "select BinData from `WanderingTrailsBGroup` where ZoneId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wanderingtrails.db", "select BinData from `WanderingTrailsBGroup` where ZoneId=?");
	}

	public static IReadOnlyList<WanderingTrailsBGroup>? GetConfigList(int p0ZoneId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WanderingTrailsBGroup> readOnlyList = (IReadOnlyList<WanderingTrailsBGroup>)ConfigCommon.GetConfig($"{"WanderingTrailsBGroupByZoneId"}#{p0ZoneId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ZoneId", (object)p0ZoneId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ZoneId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WanderingTrailsBGroup> list = new List<WanderingTrailsBGroup>();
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
			WanderingTrailsBGroup rootAsWanderingTrailsBGroup = WanderingTrailsBGroup.GetRootAsWanderingTrailsBGroup(new ByteBuffer(array));
			list.Add(rootAsWanderingTrailsBGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WanderingTrailsBGroupByZoneId"}#{p0ZoneId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
