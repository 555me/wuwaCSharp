using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleInfoLangAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_audio.db";

	private const string FILE = "y.音频_角色音频.xlsx";

	private const string TABLE = "RoleInfoLang";

	private const string COMMAND = "select BinData from `RoleInfoLang`";

	private const string KEY_PREFIX = "RoleInfoLangAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleInfoLangAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_audio.db"),
			("文件", "y.音频_角色音频.xlsx"),
			("表名", "RoleInfoLang"),
			("语句", "select BinData from `RoleInfoLang`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_audio.db", "select BinData from `RoleInfoLang`");
	}

	public static IReadOnlyList<RoleInfoLang>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleInfoLang> readOnlyList = (IReadOnlyList<RoleInfoLang>)ConfigCommon.GetConfig("RoleInfoLangAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleInfoLang> list = new List<RoleInfoLang>();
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
			RoleInfoLang rootAsRoleInfoLang = RoleInfoLang.GetRootAsRoleInfoLang(new ByteBuffer(array));
			list.Add(rootAsRoleInfoLang);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleInfoLangAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
