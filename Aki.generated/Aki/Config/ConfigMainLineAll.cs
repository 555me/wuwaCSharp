using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMainLineAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moonchasing.db";

	private const string FILE = "z.追月节.xlsx";

	private const string TABLE = "MainLine";

	private const string COMMAND = "select BinData from `MainLine`";

	private const string KEY_PREFIX = "MainLineAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMainLineAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moonchasing.db"),
			("文件", "z.追月节.xlsx"),
			("表名", "MainLine"),
			("语句", "select BinData from `MainLine`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moonchasing.db", "select BinData from `MainLine`");
	}

	public static IReadOnlyList<MainLine>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MainLine> readOnlyList = (IReadOnlyList<MainLine>)ConfigCommon.GetConfig("MainLineAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MainLine> list = new List<MainLine>();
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
			MainLine rootAsMainLine = MainLine.GetRootAsMainLine(new ByteBuffer(array));
			list.Add(rootAsMainLine);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MainLineAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
