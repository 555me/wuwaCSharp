using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleVoiceLanguageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "RoleVoiceLanguage";

	private const string COMMAND = "select BinData from `RoleVoiceLanguage`";

	private const string KEY_PREFIX = "RoleVoiceLanguageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleVoiceLanguageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_menu.db"),
			("文件", "s.设置系统.xlsx"),
			("表名", "RoleVoiceLanguage"),
			("语句", "select BinData from `RoleVoiceLanguage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `RoleVoiceLanguage`");
	}

	public static IReadOnlyList<RoleVoiceLanguage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleVoiceLanguage> readOnlyList = (IReadOnlyList<RoleVoiceLanguage>)ConfigCommon.GetConfig("RoleVoiceLanguageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleVoiceLanguage> list = new List<RoleVoiceLanguage>();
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
			RoleVoiceLanguage rootAsRoleVoiceLanguage = RoleVoiceLanguage.GetRootAsRoleVoiceLanguage(new ByteBuffer(array));
			list.Add(rootAsRoleVoiceLanguage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleVoiceLanguageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
