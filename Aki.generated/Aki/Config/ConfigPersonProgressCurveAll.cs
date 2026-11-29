using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPersonProgressCurveAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_anniversaryt.db";

	private const string FILE = "z.周年庆主题活动.xlsx";

	private const string TABLE = "PersonProgressCurve";

	private const string COMMAND = "select BinData from `PersonProgressCurve`";

	private const string KEY_PREFIX = "PersonProgressCurveAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPersonProgressCurveAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_anniversaryt.db"),
			("文件", "z.周年庆主题活动.xlsx"),
			("表名", "PersonProgressCurve"),
			("语句", "select BinData from `PersonProgressCurve`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_anniversaryt.db", "select BinData from `PersonProgressCurve`");
	}

	public static IReadOnlyList<PersonProgressCurve>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PersonProgressCurve> readOnlyList = (IReadOnlyList<PersonProgressCurve>)ConfigCommon.GetConfig("PersonProgressCurveAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PersonProgressCurve> list = new List<PersonProgressCurve>();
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
			PersonProgressCurve rootAsPersonProgressCurve = PersonProgressCurve.GetRootAsPersonProgressCurve(new ByteBuffer(array));
			list.Add(rootAsPersonProgressCurve);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PersonProgressCurveAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
