using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDartSkillConfigAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dartskillconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/f.飞镖技能/*.csv*";

	private const string TABLE = "DartSkillConfig";

	private const string COMMAND = "select BinData from `DartSkillConfig`";

	private const string KEY_PREFIX = "DartSkillConfigAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDartSkillConfigAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dartskillconfig.db"),
			("文件", "k.可视化编辑/c.Csv/f.飞镖技能/*.csv*"),
			("表名", "DartSkillConfig"),
			("语句", "select BinData from `DartSkillConfig`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dartskillconfig.db", "select BinData from `DartSkillConfig`");
	}

	public static IReadOnlyList<DartSkillConfig>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DartSkillConfig> readOnlyList = (IReadOnlyList<DartSkillConfig>)ConfigCommon.GetConfig("DartSkillConfigAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DartSkillConfig> list = new List<DartSkillConfig>();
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
			DartSkillConfig rootAsDartSkillConfig = DartSkillConfig.GetRootAsDartSkillConfig(new ByteBuffer(array));
			list.Add(rootAsDartSkillConfig);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DartSkillConfigAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
