using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFormationPropertyAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_formationproperty.db";

	private const string FILE = "d.队伍属性表.xlsx";

	private const string TABLE = "FormationProperty";

	private const string COMMAND = "select BinData from `FormationProperty`";

	private const string KEY_PREFIX = "FormationPropertyAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFormationPropertyAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_formationproperty.db"),
			("文件", "d.队伍属性表.xlsx"),
			("表名", "FormationProperty"),
			("语句", "select BinData from `FormationProperty`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_formationproperty.db", "select BinData from `FormationProperty`");
	}

	public static IReadOnlyList<FormationProperty>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FormationProperty> readOnlyList = (IReadOnlyList<FormationProperty>)ConfigCommon.GetConfig("FormationPropertyAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FormationProperty> list = new List<FormationProperty>();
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
			FormationProperty rootAsFormationProperty = FormationProperty.GetRootAsFormationProperty(new ByteBuffer(array));
			list.Add(rootAsFormationProperty);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FormationPropertyAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
