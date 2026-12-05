using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKSCDamageByKscGameplayType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_kscdamage.db";

	private const string FILE = "s.SimpleCombat结算.xlsx";

	private const string TABLE = "KSCDamage";

	private const string COMMAND = "select BinData from `KSCDamage` where KscGameplayType=?";

	private const string KEY_PREFIX = "KSCDamageByKscGameplayType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKSCDamageByKscGameplayType()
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
			("语句", "select BinData from `KSCDamage` where KscGameplayType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_kscdamage.db", "select BinData from `KSCDamage` where KscGameplayType=?");
	}

	public static IReadOnlyList<KSCDamage>? GetConfigList(int p0KscGameplayType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KSCDamage> readOnlyList = (IReadOnlyList<KSCDamage>)ConfigCommon.GetConfig($"{"KSCDamageByKscGameplayType"}#{p0KscGameplayType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("KscGameplayType", (object)p0KscGameplayType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0KscGameplayType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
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
			ConfigCommon.SaveConfig($"{"KSCDamageByKscGameplayType"}#{p0KscGameplayType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
