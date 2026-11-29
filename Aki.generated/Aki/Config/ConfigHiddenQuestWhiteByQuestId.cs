using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHiddenQuestWhiteByQuestId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "HiddenQuestWhite";

	private const string COMMAND = "select BinData from `HiddenQuestWhite` where QuestId=?";

	private const string KEY_PREFIX = "HiddenQuestWhiteByQuestId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHiddenQuestWhiteByQuestId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "HiddenQuestWhite"),
			("语句", "select BinData from `HiddenQuestWhite` where QuestId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `HiddenQuestWhite` where QuestId=?");
	}

	public static HiddenQuestWhite? GetConfig(int p0QuestId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"HiddenQuestWhiteByQuestId"}#{p0QuestId}");
			if (configBuffer != null)
			{
				return HiddenQuestWhite.GetRootAsHiddenQuestWhite(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("QuestId", (object)p0QuestId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0QuestId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		HiddenQuestWhite rootAsHiddenQuestWhite = HiddenQuestWhite.GetRootAsHiddenQuestWhite(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"HiddenQuestWhiteByQuestId"}#{p0QuestId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsHiddenQuestWhite;
	}
}
