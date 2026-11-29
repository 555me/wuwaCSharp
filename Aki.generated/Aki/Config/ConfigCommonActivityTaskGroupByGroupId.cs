using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonActivityTaskGroupByGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "h.活动通用奖励.xlsx";

	private const string TABLE = "CommonActivityTaskGroup";

	private const string COMMAND = "select BinData from `CommonActivityTaskGroup` where GruopId=?";

	private const string KEY_PREFIX = "CommonActivityTaskGroupByGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonActivityTaskGroupByGroupId()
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
			("表名", "CommonActivityTaskGroup"),
			("语句", "select BinData from `CommonActivityTaskGroup` where GruopId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `CommonActivityTaskGroup` where GruopId=?");
	}

	public static IReadOnlyList<CommonActivityTaskGroup>? GetConfigList(int p0GruopId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CommonActivityTaskGroup> readOnlyList = (IReadOnlyList<CommonActivityTaskGroup>)ConfigCommon.GetConfig($"{"CommonActivityTaskGroupByGroupId"}#{p0GruopId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("GruopId", (object)p0GruopId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0GruopId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<CommonActivityTaskGroup> list = new List<CommonActivityTaskGroup>();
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
			CommonActivityTaskGroup rootAsCommonActivityTaskGroup = CommonActivityTaskGroup.GetRootAsCommonActivityTaskGroup(new ByteBuffer(array));
			list.Add(rootAsCommonActivityTaskGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"CommonActivityTaskGroupByGroupId"}#{p0GruopId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
