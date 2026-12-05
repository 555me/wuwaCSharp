using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleVoiceLanguageByLanguageId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_menu.db";

	private const string FILE = "s.设置系统.xlsx";

	private const string TABLE = "RoleVoiceLanguage";

	private const string COMMAND = "select BinData from `RoleVoiceLanguage` where LanguageId=?";

	private const string KEY_PREFIX = "RoleVoiceLanguageByLanguageId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleVoiceLanguageByLanguageId()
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
			("语句", "select BinData from `RoleVoiceLanguage` where LanguageId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_menu.db", "select BinData from `RoleVoiceLanguage` where LanguageId=?");
	}

	public static RoleVoiceLanguage? GetConfig(int p0LanguageId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleVoiceLanguageByLanguageId"}#{p0LanguageId}");
			if (configBuffer != null)
			{
				return RoleVoiceLanguage.GetRootAsRoleVoiceLanguage(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("LanguageId", (object)p0LanguageId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0LanguageId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleVoiceLanguage rootAsRoleVoiceLanguage = RoleVoiceLanguage.GetRootAsRoleVoiceLanguage(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleVoiceLanguageByLanguageId"}#{p0LanguageId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleVoiceLanguage;
	}
}
