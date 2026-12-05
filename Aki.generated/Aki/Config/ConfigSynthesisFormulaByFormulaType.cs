using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSynthesisFormulaByFormulaType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_compose.db";

	private const string FILE = "h.合成.xlsx";

	private const string TABLE = "SynthesisFormula";

	private const string COMMAND = "select BinData from `SynthesisFormula` where FormulaType=?";

	private const string KEY_PREFIX = "SynthesisFormulaByFormulaType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSynthesisFormulaByFormulaType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_compose.db"),
			("文件", "h.合成.xlsx"),
			("表名", "SynthesisFormula"),
			("语句", "select BinData from `SynthesisFormula` where FormulaType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_compose.db", "select BinData from `SynthesisFormula` where FormulaType=?");
	}

	public static IReadOnlyList<SynthesisFormula>? GetConfigList(int p0FormulaType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SynthesisFormula> readOnlyList = (IReadOnlyList<SynthesisFormula>)ConfigCommon.GetConfig($"{"SynthesisFormulaByFormulaType"}#{p0FormulaType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("FormulaType", (object)p0FormulaType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0FormulaType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SynthesisFormula> list = new List<SynthesisFormula>();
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
			SynthesisFormula rootAsSynthesisFormula = SynthesisFormula.GetRootAsSynthesisFormula(new ByteBuffer(array));
			list.Add(rootAsSynthesisFormula);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SynthesisFormulaByFormulaType"}#{p0FormulaType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
