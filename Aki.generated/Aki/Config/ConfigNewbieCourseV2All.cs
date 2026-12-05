using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewbieCourseV2All : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newbiecourse.db";

	private const string FILE = "x.新手历程活动.xlsx";

	private const string TABLE = "NewbieCourseV2";

	private const string COMMAND = "select BinData from `NewbieCourseV2`";

	private const string KEY_PREFIX = "NewbieCourseV2All";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewbieCourseV2All()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newbiecourse.db"),
			("文件", "x.新手历程活动.xlsx"),
			("表名", "NewbieCourseV2"),
			("语句", "select BinData from `NewbieCourseV2`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newbiecourse.db", "select BinData from `NewbieCourseV2`");
	}

	public static IReadOnlyList<NewbieCourseV2>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewbieCourseV2> readOnlyList = (IReadOnlyList<NewbieCourseV2>)ConfigCommon.GetConfig("NewbieCourseV2All");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewbieCourseV2> list = new List<NewbieCourseV2>();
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
			NewbieCourseV2 rootAsNewbieCourseV = NewbieCourseV2.GetRootAsNewbieCourseV2(new ByteBuffer(array));
			list.Add(rootAsNewbieCourseV);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewbieCourseV2All", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
