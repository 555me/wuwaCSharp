using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPlayerTitleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_personaltitle.db";

	private const string FILE = "c.称号.xlsx";

	private const string TABLE = "PlayerTitle";

	private const string COMMAND = "select BinData from `PlayerTitle`";

	private const string KEY_PREFIX = "PlayerTitleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPlayerTitleAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_personaltitle.db"),
			("文件", "c.称号.xlsx"),
			("表名", "PlayerTitle"),
			("语句", "select BinData from `PlayerTitle`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_personaltitle.db", "select BinData from `PlayerTitle`");
	}

	public static IReadOnlyList<PlayerTitle>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PlayerTitle> readOnlyList = (IReadOnlyList<PlayerTitle>)ConfigCommon.GetConfig("PlayerTitleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PlayerTitle> list = new List<PlayerTitle>();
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
			PlayerTitle rootAsPlayerTitle = PlayerTitle.GetRootAsPlayerTitle(new ByteBuffer(array));
			list.Add(rootAsPlayerTitle);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PlayerTitleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
