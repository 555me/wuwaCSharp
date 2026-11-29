using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigForgeFormulaByFormulaItemId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_forge.db";

	private const string FILE = "d.锻造.xlsx";

	private const string TABLE = "ForgeFormula";

	private const string COMMAND = "select BinData from `ForgeFormula` where FormulaItemId=?";

	private const string KEY_PREFIX = "ForgeFormulaByFormulaItemId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigForgeFormulaByFormulaItemId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_forge.db"),
			("文件", "d.锻造.xlsx"),
			("表名", "ForgeFormula"),
			("语句", "select BinData from `ForgeFormula` where FormulaItemId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_forge.db", "select BinData from `ForgeFormula` where FormulaItemId=?");
	}

	public static ForgeFormula? GetConfig(int p0FormulaItemId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"ForgeFormulaByFormulaItemId"}#{p0FormulaItemId}");
			if (configBuffer != null)
			{
				return ForgeFormula.GetRootAsForgeFormula(configBuffer);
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
		ForgeFormula rootAsForgeFormula = ForgeFormula.GetRootAsForgeFormula(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"ForgeFormulaByFormulaItemId"}#{p0FormulaItemId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsForgeFormula;
	}
}
