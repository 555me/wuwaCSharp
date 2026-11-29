using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomFetterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomFetter";

	private const string COMMAND = "select BinData from `PhantomFetter`";

	private const string KEY_PREFIX = "PhantomFetterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomFetterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phantom.db"),
			("文件", "h.幻象.xlsx"),
			("表名", "PhantomFetter"),
			("语句", "select BinData from `PhantomFetter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomFetter`");
	}

	public static IReadOnlyList<PhantomFetter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomFetter> readOnlyList = (IReadOnlyList<PhantomFetter>)ConfigCommon.GetConfig("PhantomFetterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomFetter> list = new List<PhantomFetter>();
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
			PhantomFetter rootAsPhantomFetter = PhantomFetter.GetRootAsPhantomFetter(new ByteBuffer(array));
			list.Add(rootAsPhantomFetter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomFetterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
