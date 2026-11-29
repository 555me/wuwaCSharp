using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFuncMenuWheelAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roulette.db";

	private const string FILE = "l.轮盘.xlsx";

	private const string TABLE = "FuncMenuWheel";

	private const string COMMAND = "select BinData from `FuncMenuWheel`";

	private const string KEY_PREFIX = "FuncMenuWheelAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFuncMenuWheelAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roulette.db"),
			("文件", "l.轮盘.xlsx"),
			("表名", "FuncMenuWheel"),
			("语句", "select BinData from `FuncMenuWheel`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roulette.db", "select BinData from `FuncMenuWheel`");
	}

	public static IReadOnlyList<FuncMenuWheel>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FuncMenuWheel> readOnlyList = (IReadOnlyList<FuncMenuWheel>)ConfigCommon.GetConfig("FuncMenuWheelAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FuncMenuWheel> list = new List<FuncMenuWheel>();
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
			FuncMenuWheel rootAsFuncMenuWheel = FuncMenuWheel.GetRootAsFuncMenuWheel(new ByteBuffer(array));
			list.Add(rootAsFuncMenuWheel);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FuncMenuWheelAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
