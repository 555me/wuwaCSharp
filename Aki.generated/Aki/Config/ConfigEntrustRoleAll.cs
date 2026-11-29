using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntrustRoleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moonchasing.db";

	private const string FILE = "z.追月节.xlsx";

	private const string TABLE = "EntrustRole";

	private const string COMMAND = "select BinData from `EntrustRole`";

	private const string KEY_PREFIX = "EntrustRoleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntrustRoleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moonchasing.db"),
			("文件", "z.追月节.xlsx"),
			("表名", "EntrustRole"),
			("语句", "select BinData from `EntrustRole`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moonchasing.db", "select BinData from `EntrustRole`");
	}

	public static IReadOnlyList<EntrustRole>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<EntrustRole> readOnlyList = (IReadOnlyList<EntrustRole>)ConfigCommon.GetConfig("EntrustRoleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<EntrustRole> list = new List<EntrustRole>();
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
			EntrustRole rootAsEntrustRole = EntrustRole.GetRootAsEntrustRole(new ByteBuffer(array));
			list.Add(rootAsEntrustRole);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("EntrustRoleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
