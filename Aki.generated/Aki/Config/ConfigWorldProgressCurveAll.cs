using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWorldProgressCurveAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_anniversaryt.db";

	private const string FILE = "z.周年庆主题活动.xlsx";

	private const string TABLE = "WorldProgressCurve";

	private const string COMMAND = "select BinData from `WorldProgressCurve`";

	private const string KEY_PREFIX = "WorldProgressCurveAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWorldProgressCurveAll()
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
			("表名", "WorldProgressCurve"),
			("语句", "select BinData from `WorldProgressCurve`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_anniversaryt.db", "select BinData from `WorldProgressCurve`");
	}

	public static IReadOnlyList<WorldProgressCurve>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WorldProgressCurve> readOnlyList = (IReadOnlyList<WorldProgressCurve>)ConfigCommon.GetConfig("WorldProgressCurveAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<WorldProgressCurve> list = new List<WorldProgressCurve>();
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
			WorldProgressCurve rootAsWorldProgressCurve = WorldProgressCurve.GetRootAsWorldProgressCurve(new ByteBuffer(array));
			list.Add(rootAsWorldProgressCurve);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("WorldProgressCurveAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
