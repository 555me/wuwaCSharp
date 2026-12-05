using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigGiantTotalProgressAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_giant.db";

	private const string FILE = "j.巨人信物.xlsx";

	private const string TABLE = "GiantTotalProgress";

	private const string COMMAND = "select BinData from `GiantTotalProgress`";

	private const string KEY_PREFIX = "GiantTotalProgressAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigGiantTotalProgressAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_giant.db"),
			("文件", "j.巨人信物.xlsx"),
			("表名", "GiantTotalProgress"),
			("语句", "select BinData from `GiantTotalProgress`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_giant.db", "select BinData from `GiantTotalProgress`");
	}

	public static IReadOnlyList<GiantTotalProgress>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<GiantTotalProgress> readOnlyList = (IReadOnlyList<GiantTotalProgress>)ConfigCommon.GetConfig("GiantTotalProgressAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<GiantTotalProgress> list = new List<GiantTotalProgress>();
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
			GiantTotalProgress rootAsGiantTotalProgress = GiantTotalProgress.GetRootAsGiantTotalProgress(new ByteBuffer(array));
			list.Add(rootAsGiantTotalProgress);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("GiantTotalProgressAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
