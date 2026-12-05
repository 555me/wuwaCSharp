using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFuncMenuReplaceAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roulette.db";

	private const string FILE = "l.轮盘.xlsx";

	private const string TABLE = "FuncMenuReplace";

	private const string COMMAND = "select BinData from `FuncMenuReplace`";

	private const string KEY_PREFIX = "FuncMenuReplaceAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFuncMenuReplaceAll()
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
			("表名", "FuncMenuReplace"),
			("语句", "select BinData from `FuncMenuReplace`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roulette.db", "select BinData from `FuncMenuReplace`");
	}

	public static IReadOnlyList<FuncMenuReplace>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FuncMenuReplace> readOnlyList = (IReadOnlyList<FuncMenuReplace>)ConfigCommon.GetConfig("FuncMenuReplaceAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FuncMenuReplace> list = new List<FuncMenuReplace>();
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
			FuncMenuReplace rootAsFuncMenuReplace = FuncMenuReplace.GetRootAsFuncMenuReplace(new ByteBuffer(array));
			list.Add(rootAsFuncMenuReplace);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FuncMenuReplaceAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
