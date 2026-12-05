using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDamageByAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_damage.db";

	private const string FILE = "j.结算.xlsx";

	private const string TABLE = "Damage";

	private const string COMMAND = "select BinData from `Damage`";

	private const string KEY_PREFIX = "DamageByAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDamageByAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_damage.db"),
			("文件", "j.结算.xlsx"),
			("表名", "Damage"),
			("语句", "select BinData from `Damage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_damage.db", "select BinData from `Damage`");
	}

	public static IReadOnlyList<Damage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Damage> readOnlyList = (IReadOnlyList<Damage>)ConfigCommon.GetConfig("DamageByAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Damage> list = new List<Damage>();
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
			Damage rootAsDamage = Damage.GetRootAsDamage(new ByteBuffer(array));
			list.Add(rootAsDamage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DamageByAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
