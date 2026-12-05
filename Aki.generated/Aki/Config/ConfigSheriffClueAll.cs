using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSheriffClueAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_sheriff.db";

	private const string FILE = "m.明慎台系统.xlsx";

	private const string TABLE = "SheriffClue";

	private const string COMMAND = "select BinData from `SheriffClue`";

	private const string KEY_PREFIX = "SheriffClueAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSheriffClueAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_sheriff.db"),
			("文件", "m.明慎台系统.xlsx"),
			("表名", "SheriffClue"),
			("语句", "select BinData from `SheriffClue`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_sheriff.db", "select BinData from `SheriffClue`");
	}

	public static IReadOnlyList<SheriffClue>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<SheriffClue> readOnlyList = (IReadOnlyList<SheriffClue>)ConfigCommon.GetConfig("SheriffClueAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<SheriffClue> list = new List<SheriffClue>();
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
			SheriffClue rootAsSheriffClue = SheriffClue.GetRootAsSheriffClue(new ByteBuffer(array));
			list.Add(rootAsSheriffClue);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("SheriffClueAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
