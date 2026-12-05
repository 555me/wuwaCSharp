using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSpringFestivalAreaByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_spring26.db";

	private const string FILE = "c.3.1春节活动外围.xlsx";

	private const string TABLE = "SpringFestivalArea";

	private const string COMMAND = "select BinData from `SpringFestivalArea`";

	private const string KEY_PREFIX = "SpringFestivalAreaByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSpringFestivalAreaByAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_spring26.db"),
			("文件", "c.3.1春节活动外围.xlsx"),
			("表名", "SpringFestivalArea"),
			("语句", "select BinData from `SpringFestivalArea`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_spring26.db", "select BinData from `SpringFestivalArea`");
	}

	public static IReadOnlyList<SpringFestivalArea>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SpringFestivalArea> readOnlyList = (IReadOnlyList<SpringFestivalArea>)ConfigCommon.GetConfig("SpringFestivalAreaByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SpringFestivalArea> list = new List<SpringFestivalArea>();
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
			SpringFestivalArea rootAsSpringFestivalArea = SpringFestivalArea.GetRootAsSpringFestivalArea(new ByteBuffer(array));
			list.Add(rootAsSpringFestivalArea);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SpringFestivalAreaByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
