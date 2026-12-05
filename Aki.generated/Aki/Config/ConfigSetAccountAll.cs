using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSetAccountAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_platformchannel.db";

	private const string FILE = "p.平台渠道.xlsx";

	private const string TABLE = "SetAccount";

	private const string COMMAND = "select BinData from `SetAccount` where PackageType!=?";

	private const string KEY_PREFIX = "SetAccountAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSetAccountAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_platformchannel.db"),
			("文件", "p.平台渠道.xlsx"),
			("表名", "SetAccount"),
			("语句", "select BinData from `SetAccount` where PackageType!=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_platformchannel.db", "select BinData from `SetAccount` where PackageType!=?");
	}

	public static IReadOnlyList<SetAccount>? GetConfigList(int p0PackageType, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SetAccount> readOnlyList = (IReadOnlyList<SetAccount>)ConfigCommon.GetConfig($"{"SetAccountAll"}#{p0PackageType}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PackageType", (object)p0PackageType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PackageType, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<SetAccount> list = new List<SetAccount>();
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
			SetAccount rootAsSetAccount = SetAccount.GetRootAsSetAccount(new ByteBuffer(array));
			list.Add(rootAsSetAccount);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"SetAccountAll"}#{p0PackageType}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
