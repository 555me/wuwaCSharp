using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonActivityBpLevelByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "h.活动通用奖励.xlsx";

	private const string TABLE = "CommonActivityBpLevel";

	private const string COMMAND = "select BinData from `CommonActivityBpLevel` where GroupId=?";

	private const string KEY_PREFIX = "CommonActivityBpLevelByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonActivityBpLevelByGroupId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dicegame.db"),
			("文件", "h.活动通用奖励.xlsx"),
			("表名", "CommonActivityBpLevel"),
			("语句", "select BinData from `CommonActivityBpLevel` where GroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `CommonActivityBpLevel` where GroupId=?");
	}

	public static IReadOnlyList<CommonActivityBpLevel>? GetConfigList(int p0GroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CommonActivityBpLevel> readOnlyList = (IReadOnlyList<CommonActivityBpLevel>)ConfigCommon.GetConfig($"{"CommonActivityBpLevelByGroupId"}#{p0GroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GroupId", (object)p0GroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<CommonActivityBpLevel> list = new List<CommonActivityBpLevel>();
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
			CommonActivityBpLevel rootAsCommonActivityBpLevel = CommonActivityBpLevel.GetRootAsCommonActivityBpLevel(new ByteBuffer(array));
			list.Add(rootAsCommonActivityBpLevel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CommonActivityBpLevelByGroupId"}#{p0GroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
