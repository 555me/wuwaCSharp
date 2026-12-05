using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhantomRarityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phantom.db";

	private const string FILE = "h.幻象.xlsx";

	private const string TABLE = "PhantomRarity";

	private const string COMMAND = "select BinData from `PhantomRarity`";

	private const string KEY_PREFIX = "PhantomRarityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhantomRarityAll()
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
			("表名", "PhantomRarity"),
			("语句", "select BinData from `PhantomRarity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phantom.db", "select BinData from `PhantomRarity`");
	}

	public static IReadOnlyList<PhantomRarity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhantomRarity> readOnlyList = (IReadOnlyList<PhantomRarity>)ConfigCommon.GetConfig("PhantomRarityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhantomRarity> list = new List<PhantomRarity>();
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
			PhantomRarity rootAsPhantomRarity = PhantomRarity.GetRootAsPhantomRarity(new ByteBuffer(array));
			list.Add(rootAsPhantomRarity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhantomRarityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
