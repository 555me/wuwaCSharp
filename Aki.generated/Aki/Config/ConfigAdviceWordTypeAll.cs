using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAdviceWordTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_advice.db";

	private const string FILE = "s.溯言.xlsx";

	private const string TABLE = "AdviceWordType";

	private const string COMMAND = "select BinData from `AdviceWordType`";

	private const string KEY_PREFIX = "AdviceWordTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAdviceWordTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_advice.db"),
			("文件", "s.溯言.xlsx"),
			("表名", "AdviceWordType"),
			("语句", "select BinData from `AdviceWordType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_advice.db", "select BinData from `AdviceWordType`");
	}

	public static IReadOnlyList<AdviceWordType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AdviceWordType> readOnlyList = (IReadOnlyList<AdviceWordType>)ConfigCommon.GetConfig("AdviceWordTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AdviceWordType> list = new List<AdviceWordType>();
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
			AdviceWordType rootAsAdviceWordType = AdviceWordType.GetRootAsAdviceWordType(new ByteBuffer(array));
			list.Add(rootAsAdviceWordType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AdviceWordTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
