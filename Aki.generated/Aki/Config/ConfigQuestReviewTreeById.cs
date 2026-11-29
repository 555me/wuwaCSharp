using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQuestReviewTreeById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_questreview.db";

	private const string FILE = "j.剧情历程.xlsx";

	private const string TABLE = "QuestReviewTree";

	private const string COMMAND = "select BinData from `QuestReviewTree` where Id=?";

	private const string KEY_PREFIX = "QuestReviewTreeById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQuestReviewTreeById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_questreview.db"),
			("文件", "j.剧情历程.xlsx"),
			("表名", "QuestReviewTree"),
			("语句", "select BinData from `QuestReviewTree` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_questreview.db", "select BinData from `QuestReviewTree` where Id=?");
	}

	public static QuestReviewTree? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"QuestReviewTreeById"}#{p0Id}");
			if (configBuffer != null)
			{
				return QuestReviewTree.GetRootAsQuestReviewTree(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		QuestReviewTree rootAsQuestReviewTree = QuestReviewTree.GetRootAsQuestReviewTree(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"QuestReviewTreeById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsQuestReviewTree;
	}
}
