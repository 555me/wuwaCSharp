using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMonsterExplicitAttrParamAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_monsterexplicitattr.db";

	private const string FILE = "g.怪物防御值外显.xlsx";

	private const string TABLE = "MonsterExplicitAttrParam";

	private const string COMMAND = "select BinData from `MonsterExplicitAttrParam`";

	private const string KEY_PREFIX = "MonsterExplicitAttrParamAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMonsterExplicitAttrParamAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_monsterexplicitattr.db"),
			("文件", "g.怪物防御值外显.xlsx"),
			("表名", "MonsterExplicitAttrParam"),
			("语句", "select BinData from `MonsterExplicitAttrParam`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_monsterexplicitattr.db", "select BinData from `MonsterExplicitAttrParam`");
	}

	public static IReadOnlyList<MonsterExplicitAttrParam>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MonsterExplicitAttrParam> readOnlyList = (IReadOnlyList<MonsterExplicitAttrParam>)ConfigCommon.GetConfig("MonsterExplicitAttrParamAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MonsterExplicitAttrParam> list = new List<MonsterExplicitAttrParam>();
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
			MonsterExplicitAttrParam rootAsMonsterExplicitAttrParam = MonsterExplicitAttrParam.GetRootAsMonsterExplicitAttrParam(new ByteBuffer(array));
			list.Add(rootAsMonsterExplicitAttrParam);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MonsterExplicitAttrParamAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
