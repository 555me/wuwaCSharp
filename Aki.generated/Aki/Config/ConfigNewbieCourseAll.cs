using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewbieCourseAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newbiecourse.db";

	private const string FILE = "x.新手历程活动.xlsx";

	private const string TABLE = "NewbieCourse";

	private const string COMMAND = "select BinData from `NewbieCourse`";

	private const string KEY_PREFIX = "NewbieCourseAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewbieCourseAll()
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
			("表名", "NewbieCourse"),
			("语句", "select BinData from `NewbieCourse`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newbiecourse.db", "select BinData from `NewbieCourse`");
	}

	public static IReadOnlyList<NewbieCourse>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewbieCourse> readOnlyList = (IReadOnlyList<NewbieCourse>)ConfigCommon.GetConfig("NewbieCourseAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<NewbieCourse> list = new List<NewbieCourse>();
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
			NewbieCourse rootAsNewbieCourse = NewbieCourse.GetRootAsNewbieCourse(new ByteBuffer(array));
			list.Add(rootAsNewbieCourse);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("NewbieCourseAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
