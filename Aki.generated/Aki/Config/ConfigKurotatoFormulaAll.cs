using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKurotatoFormulaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kurotato.db";

	private const string FILE = "t.土豆兄弟_局内.xlsx";

	private const string TABLE = "KurotatoFormula";

	private const string COMMAND = "select BinData from `KurotatoFormula`";

	private const string KEY_PREFIX = "KurotatoFormulaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKurotatoFormulaAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kurotato.db"),
			("文件", "t.土豆兄弟_局内.xlsx"),
			("表名", "KurotatoFormula"),
			("语句", "select BinData from `KurotatoFormula`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kurotato.db", "select BinData from `KurotatoFormula`");
	}

	public static IReadOnlyList<KurotatoFormula>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KurotatoFormula> readOnlyList = (IReadOnlyList<KurotatoFormula>)ConfigCommon.GetConfig("KurotatoFormulaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KurotatoFormula> list = new List<KurotatoFormula>();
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
			KurotatoFormula rootAsKurotatoFormula = KurotatoFormula.GetRootAsKurotatoFormula(new ByteBuffer(array));
			list.Add(rootAsKurotatoFormula);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KurotatoFormulaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
