using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCookFormulaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cook.db";

	private const string FILE = "p.烹饪.xlsx";

	private const string TABLE = "CookFormula";

	private const string COMMAND = "select BinData from `CookFormula`";

	private const string KEY_PREFIX = "CookFormulaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCookFormulaAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_cook.db"),
			("文件", "p.烹饪.xlsx"),
			("表名", "CookFormula"),
			("语句", "select BinData from `CookFormula`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cook.db", "select BinData from `CookFormula`");
	}

	public static IReadOnlyList<CookFormula>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CookFormula> readOnlyList = (IReadOnlyList<CookFormula>)ConfigCommon.GetConfig("CookFormulaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CookFormula> list = new List<CookFormula>();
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
			CookFormula rootAsCookFormula = CookFormula.GetRootAsCookFormula(new ByteBuffer(array));
			list.Add(rootAsCookFormula);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CookFormulaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
