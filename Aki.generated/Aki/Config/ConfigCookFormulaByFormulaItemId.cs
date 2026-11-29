using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCookFormulaByFormulaItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_cook.db";

	private const string FILE = "p.烹饪.xlsx";

	private const string TABLE = "CookFormula";

	private const string COMMAND = "select BinData from `CookFormula` where FormulaItemId=?";

	private const string KEY_PREFIX = "CookFormulaByFormulaItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCookFormulaByFormulaItemId()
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
			("语句", "select BinData from `CookFormula` where FormulaItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_cook.db", "select BinData from `CookFormula` where FormulaItemId=?");
	}

	public static CookFormula? GetConfig(int p0FormulaItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CookFormulaByFormulaItemId"}#{p0FormulaItemId}");
			if (configBuffer != null)
			{
				return CookFormula.GetRootAsCookFormula(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FormulaItemId", (object)p0FormulaItemId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FormulaItemId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		CookFormula rootAsCookFormula = CookFormula.GetRootAsCookFormula(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CookFormulaByFormulaItemId"}#{p0FormulaItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCookFormula;
	}
}
