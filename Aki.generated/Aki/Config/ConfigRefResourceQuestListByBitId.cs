using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRefResourceQuestListByBitId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_refresourcequestlist.db";

	private const string FILE = "UniverseEditor/QuestRefMapBlockConfig/RefResourceQuestList.csv";

	private const string TABLE = "RefResourceQuestList";

	private const string COMMAND = "select BinData from `RefResourceQuestList` where BitId=?";

	private const string KEY_PREFIX = "RefResourceQuestListByBitId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRefResourceQuestListByBitId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_refresourcequestlist.db"),
			("文件", "UniverseEditor/QuestRefMapBlockConfig/RefResourceQuestList.csv"),
			("表名", "RefResourceQuestList"),
			("语句", "select BinData from `RefResourceQuestList` where BitId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_refresourcequestlist.db", "select BinData from `RefResourceQuestList` where BitId=?");
	}

	public static RefResourceQuestList? GetConfig(int p0BitId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RefResourceQuestListByBitId"}#{p0BitId}");
			if (configBuffer != null)
			{
				return RefResourceQuestList.GetRootAsRefResourceQuestList(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BitId", (object)p0BitId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BitId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RefResourceQuestList rootAsRefResourceQuestList = RefResourceQuestList.GetRootAsRefResourceQuestList(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RefResourceQuestListByBitId"}#{p0BitId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRefResourceQuestList;
	}
}
