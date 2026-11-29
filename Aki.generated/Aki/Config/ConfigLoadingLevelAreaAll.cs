using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLoadingLevelAreaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_loadingtips.db";

	private const string FILE = "z.载入提示.xlsx";

	private const string TABLE = "LoadingLevelArea";

	private const string COMMAND = "select BinData from `LoadingLevelArea`";

	private const string KEY_PREFIX = "LoadingLevelAreaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLoadingLevelAreaAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_loadingtips.db"),
			("文件", "z.载入提示.xlsx"),
			("表名", "LoadingLevelArea"),
			("语句", "select BinData from `LoadingLevelArea`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_loadingtips.db", "select BinData from `LoadingLevelArea`");
	}

	public static IReadOnlyList<LoadingLevelArea>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LoadingLevelArea> readOnlyList = (IReadOnlyList<LoadingLevelArea>)ConfigCommon.GetConfig("LoadingLevelAreaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<LoadingLevelArea> list = new List<LoadingLevelArea>();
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
			LoadingLevelArea rootAsLoadingLevelArea = LoadingLevelArea.GetRootAsLoadingLevelArea(new ByteBuffer(array));
			list.Add(rootAsLoadingLevelArea);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("LoadingLevelAreaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
