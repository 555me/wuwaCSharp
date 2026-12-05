using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigKSCBuffAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_tdbuff.db";

	private const string FILE = "s.SimpleCombatBuff.xlsx";

	private const string TABLE = "KSCBuff";

	private const string COMMAND = "select BinData from `KSCBuff`";

	private const string KEY_PREFIX = "KSCBuffAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigKSCBuffAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_tdbuff.db"),
			("文件", "s.SimpleCombatBuff.xlsx"),
			("表名", "KSCBuff"),
			("语句", "select BinData from `KSCBuff`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_tdbuff.db", "select BinData from `KSCBuff`");
	}

	public static IReadOnlyList<KSCBuff>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<KSCBuff> readOnlyList = (IReadOnlyList<KSCBuff>)ConfigCommon.GetConfig("KSCBuffAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<KSCBuff> list = new List<KSCBuff>();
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
			KSCBuff rootAsKSCBuff = KSCBuff.GetRootAsKSCBuff(new ByteBuffer(array));
			list.Add(rootAsKSCBuff);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("KSCBuffAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
