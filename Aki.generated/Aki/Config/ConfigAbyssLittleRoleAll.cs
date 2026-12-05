using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssLittleRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabysssuit.db";

	private const string FILE = "s.深渊爬塔.xlsx";

	private const string TABLE = "AbyssLittleRole";

	private const string COMMAND = "select BinData from `AbyssLittleRole`";

	private const string KEY_PREFIX = "AbyssLittleRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssLittleRoleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabysssuit.db"),
			("文件", "s.深渊爬塔.xlsx"),
			("表名", "AbyssLittleRole"),
			("语句", "select BinData from `AbyssLittleRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabysssuit.db", "select BinData from `AbyssLittleRole`");
	}

	public static IReadOnlyList<AbyssLittleRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssLittleRole> readOnlyList = (IReadOnlyList<AbyssLittleRole>)ConfigCommon.GetConfig("AbyssLittleRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<AbyssLittleRole> list = new List<AbyssLittleRole>();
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
			AbyssLittleRole rootAsAbyssLittleRole = AbyssLittleRole.GetRootAsAbyssLittleRole(new ByteBuffer(array));
			list.Add(rootAsAbyssLittleRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AbyssLittleRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
