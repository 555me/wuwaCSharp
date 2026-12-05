using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleBirthdayAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_birthday.db";

	private const string FILE = "s.生日.xlsx";

	private const string TABLE = "RoleBirthday";

	private const string COMMAND = "select BinData from `RoleBirthday`";

	private const string KEY_PREFIX = "RoleBirthdayAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleBirthdayAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_birthday.db"),
			("文件", "s.生日.xlsx"),
			("表名", "RoleBirthday"),
			("语句", "select BinData from `RoleBirthday`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_birthday.db", "select BinData from `RoleBirthday`");
	}

	public static IReadOnlyList<RoleBirthday>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<RoleBirthday> readOnlyList = (IReadOnlyList<RoleBirthday>)ConfigCommon.GetConfig("RoleBirthdayAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<RoleBirthday> list = new List<RoleBirthday>();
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
			RoleBirthday rootAsRoleBirthday = RoleBirthday.GetRootAsRoleBirthday(new ByteBuffer(array));
			list.Add(rootAsRoleBirthday);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("RoleBirthdayAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
