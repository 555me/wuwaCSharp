using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomDirectRefiningAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_calabash.db";

	private const string FILE = "h.葫芦.xlsx";

	private const string TABLE = "PhantomDirectRefining";

	private const string COMMAND = "select BinData from `PhantomDirectRefining`";

	private const string KEY_PREFIX = "PhantomDirectRefiningAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomDirectRefiningAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_calabash.db"),
			("文件", "h.葫芦.xlsx"),
			("表名", "PhantomDirectRefining"),
			("语句", "select BinData from `PhantomDirectRefining`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_calabash.db", "select BinData from `PhantomDirectRefining`");
	}

	public static IReadOnlyList<PhantomDirectRefining>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomDirectRefining> readOnlyList = (IReadOnlyList<PhantomDirectRefining>)ConfigCommon.GetConfig("PhantomDirectRefiningAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomDirectRefining> list = new List<PhantomDirectRefining>();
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
			PhantomDirectRefining rootAsPhantomDirectRefining = PhantomDirectRefining.GetRootAsPhantomDirectRefining(new ByteBuffer(array));
			list.Add(rootAsPhantomDirectRefining);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomDirectRefiningAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
