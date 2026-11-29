using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSlashTowerStageInfoByInstId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_shiptower.db";

	private const string FILE = "g.割草爬塔常驻.xlsx";

	private const string TABLE = "SlashTowerStageInfo";

	private const string COMMAND = "select BinData from `SlashTowerStageInfo` where InstId=?";

	private const string KEY_PREFIX = "SlashTowerStageInfoByInstId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSlashTowerStageInfoByInstId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_shiptower.db"),
			("文件", "g.割草爬塔常驻.xlsx"),
			("表名", "SlashTowerStageInfo"),
			("语句", "select BinData from `SlashTowerStageInfo` where InstId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_shiptower.db", "select BinData from `SlashTowerStageInfo` where InstId=?");
	}

	public static SlashTowerStageInfo? GetConfig(int p0InstId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"SlashTowerStageInfoByInstId"}#{p0InstId}");
			if (configBuffer != null)
			{
				return SlashTowerStageInfo.GetRootAsSlashTowerStageInfo(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstId", (object)p0InstId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SlashTowerStageInfo rootAsSlashTowerStageInfo = SlashTowerStageInfo.GetRootAsSlashTowerStageInfo(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"SlashTowerStageInfoByInstId"}#{p0InstId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSlashTowerStageInfo;
	}

	public static IReadOnlyList<SlashTowerStageInfo>? GetConfigList(int p0InstId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SlashTowerStageInfo> readOnlyList = (IReadOnlyList<SlashTowerStageInfo>)ConfigCommon.GetConfig($"{"SlashTowerStageInfoByInstId"}#{p0InstId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("InstId", (object)p0InstId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0InstId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SlashTowerStageInfo> list = new List<SlashTowerStageInfo>();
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
			SlashTowerStageInfo rootAsSlashTowerStageInfo = SlashTowerStageInfo.GetRootAsSlashTowerStageInfo(new ByteBuffer(array));
			list.Add(rootAsSlashTowerStageInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SlashTowerStageInfoByInstId"}#{p0InstId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
