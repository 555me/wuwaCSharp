using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFunctionMenuAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_function.db";

	private const string FILE = "g.功能开启.xlsx";

	private const string TABLE = "FunctionMenu";

	private const string COMMAND = "select BinData from `FunctionMenu`";

	private const string KEY_PREFIX = "FunctionMenuAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFunctionMenuAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_function.db"),
			("文件", "g.功能开启.xlsx"),
			("表名", "FunctionMenu"),
			("语句", "select BinData from `FunctionMenu`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_function.db", "select BinData from `FunctionMenu`");
	}

	public static IReadOnlyList<FunctionMenu>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FunctionMenu> readOnlyList = (IReadOnlyList<FunctionMenu>)ConfigCommon.GetConfig("FunctionMenuAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FunctionMenu> list = new List<FunctionMenu>();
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
			FunctionMenu rootAsFunctionMenu = FunctionMenu.GetRootAsFunctionMenu(new ByteBuffer(array));
			list.Add(rootAsFunctionMenu);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FunctionMenuAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
