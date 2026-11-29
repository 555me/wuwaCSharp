using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigForgeFormulaByTypeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_forge.db";

	private const string FILE = "d.锻造.xlsx";

	private const string TABLE = "ForgeFormula";

	private const string COMMAND = "select BinData from `ForgeFormula` where TypeId=?";

	private const string KEY_PREFIX = "ForgeFormulaByTypeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigForgeFormulaByTypeId()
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
			("语句", "select BinData from `ForgeFormula` where TypeId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_forge.db", "select BinData from `ForgeFormula` where TypeId=?");
	}

	public static IReadOnlyList<ForgeFormula>? GetConfigList(int p0TypeId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ForgeFormula> readOnlyList = (IReadOnlyList<ForgeFormula>)ConfigCommon.GetConfig($"{"ForgeFormulaByTypeId"}#{p0TypeId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TypeId", (object)p0TypeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TypeId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"ForgeFormulaByTypeId"}#{p0TypeId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
