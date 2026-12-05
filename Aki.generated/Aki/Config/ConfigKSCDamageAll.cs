using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKSCDamageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kscdamage.db";

	private const string FILE = "s.SimpleCombat结算.xlsx";

	private const string TABLE = "KSCDamage";

	private const string COMMAND = "select BinData from `KSCDamage`";

	private const string KEY_PREFIX = "KSCDamageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKSCDamageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_kscdamage.db"),
			("文件", "s.SimpleCombat结算.xlsx"),
			("表名", "KSCDamage"),
			("语句", "select BinData from `KSCDamage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kscdamage.db", "select BinData from `KSCDamage`");
	}

	public static IReadOnlyList<KSCDamage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KSCDamage> readOnlyList = (IReadOnlyList<KSCDamage>)ConfigCommon.GetConfig("KSCDamageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KSCDamage> list = new List<KSCDamage>();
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
			KSCDamage rootAsKSCDamage = KSCDamage.GetRootAsKSCDamage(new ByteBuffer(array));
			list.Add(rootAsKSCDamage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KSCDamageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
