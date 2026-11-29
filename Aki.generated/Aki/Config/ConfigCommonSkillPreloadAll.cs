using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonSkillPreloadAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_common_skill_preload.db";

	private const string FILE = "Preload/CommonSkillPreload.csv";

	private const string TABLE = "CommonSkillPreload";

	private const string COMMAND = "select BinData from `CommonSkillPreload`";

	private const string KEY_PREFIX = "CommonSkillPreloadAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonSkillPreloadAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_common_skill_preload.db"),
			("文件", "Preload/CommonSkillPreload.csv"),
			("表名", "CommonSkillPreload"),
			("语句", "select BinData from `CommonSkillPreload`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_common_skill_preload.db", "select BinData from `CommonSkillPreload`");
	}

	public static IReadOnlyList<CommonSkillPreload>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CommonSkillPreload> readOnlyList = (IReadOnlyList<CommonSkillPreload>)ConfigCommon.GetConfig("CommonSkillPreloadAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CommonSkillPreload> list = new List<CommonSkillPreload>();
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
			CommonSkillPreload rootAsCommonSkillPreload = CommonSkillPreload.GetRootAsCommonSkillPreload(new ByteBuffer(array));
			list.Add(rootAsCommonSkillPreload);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CommonSkillPreloadAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
