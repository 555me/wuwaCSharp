using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssInstAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabyss.db";

	private const string FILE = "s.深渊爬塔副本.xlsx";

	private const string TABLE = "AbyssInst";

	private const string COMMAND = "select BinData from `AbyssInst`";

	private const string KEY_PREFIX = "AbyssInstAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssInstAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabyss.db"),
			("文件", "s.深渊爬塔副本.xlsx"),
			("表名", "AbyssInst"),
			("语句", "select BinData from `AbyssInst`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabyss.db", "select BinData from `AbyssInst`");
	}

	public static IReadOnlyList<AbyssInst>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssInst> readOnlyList = (IReadOnlyList<AbyssInst>)ConfigCommon.GetConfig("AbyssInstAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AbyssInst> list = new List<AbyssInst>();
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
			AbyssInst rootAsAbyssInst = AbyssInst.GetRootAsAbyssInst(new ByteBuffer(array));
			list.Add(rootAsAbyssInst);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbyssInstAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
