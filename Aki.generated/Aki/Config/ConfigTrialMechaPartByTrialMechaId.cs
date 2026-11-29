using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrialMechaPartByTrialMechaId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲试用.xlsx";

	private const string TABLE = "TrialMechaPart";

	private const string COMMAND = "select BinData from `TrialMechaPart` where TrialMechaId=?";

	private const string KEY_PREFIX = "TrialMechaPartByTrialMechaId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrialMechaPartByTrialMechaId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲试用.xlsx"),
			("表名", "TrialMechaPart"),
			("语句", "select BinData from `TrialMechaPart` where TrialMechaId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `TrialMechaPart` where TrialMechaId=?");
	}

	public static IReadOnlyList<TrialMechaPart>? GetConfigList(int p0TrialMechaId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrialMechaPart> readOnlyList = (IReadOnlyList<TrialMechaPart>)ConfigCommon.GetConfig($"{"TrialMechaPartByTrialMechaId"}#{p0TrialMechaId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TrialMechaId", (object)p0TrialMechaId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TrialMechaId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TrialMechaPart> list = new List<TrialMechaPart>();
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
			TrialMechaPart rootAsTrialMechaPart = TrialMechaPart.GetRootAsTrialMechaPart(new ByteBuffer(array));
			list.Add(rootAsTrialMechaPart);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TrialMechaPartByTrialMechaId"}#{p0TrialMechaId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
