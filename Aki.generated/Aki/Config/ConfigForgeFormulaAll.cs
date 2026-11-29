using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigForgeFormulaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_forge.db";

	private const string FILE = "d.锻造.xlsx";

	private const string TABLE = "ForgeFormula";

	private const string COMMAND = "select BinData from `ForgeFormula`";

	private const string KEY_PREFIX = "ForgeFormulaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigForgeFormulaAll()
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
			("语句", "select BinData from `ForgeFormula`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_forge.db", "select BinData from `ForgeFormula`");
	}

	public static IReadOnlyList<ForgeFormula>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ForgeFormula> readOnlyList = (IReadOnlyList<ForgeFormula>)ConfigCommon.GetConfig("ForgeFormulaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<ForgeFormula> list = new List<ForgeFormula>();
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
			ForgeFormula rootAsForgeFormula = ForgeFormula.GetRootAsForgeFormula(new ByteBuffer(array));
			list.Add(rootAsForgeFormula);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("ForgeFormulaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
