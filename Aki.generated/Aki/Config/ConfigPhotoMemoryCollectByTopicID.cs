using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoMemoryCollectByTopicID : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fragmentmemory.db";

	private const string FILE = "j.记忆手册.xlsx";

	private const string TABLE = "PhotoMemoryCollect";

	private const string COMMAND = "select BinData from `PhotoMemoryCollect` where TopicID=?";

	private const string KEY_PREFIX = "PhotoMemoryCollectByTopicID";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoMemoryCollectByTopicID()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fragmentmemory.db"),
			("文件", "j.记忆手册.xlsx"),
			("表名", "PhotoMemoryCollect"),
			("语句", "select BinData from `PhotoMemoryCollect` where TopicID=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fragmentmemory.db", "select BinData from `PhotoMemoryCollect` where TopicID=?");
	}

	public static IReadOnlyList<PhotoMemoryCollect>? GetConfigList(int p0TopicID, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoMemoryCollect> readOnlyList = (IReadOnlyList<PhotoMemoryCollect>)ConfigCommon.GetConfig($"{"PhotoMemoryCollectByTopicID"}#{p0TopicID}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TopicID", (object)p0TopicID));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TopicID, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhotoMemoryCollect> list = new List<PhotoMemoryCollect>();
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
			PhotoMemoryCollect rootAsPhotoMemoryCollect = PhotoMemoryCollect.GetRootAsPhotoMemoryCollect(new ByteBuffer(array));
			list.Add(rootAsPhotoMemoryCollect);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhotoMemoryCollectByTopicID"}#{p0TopicID}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
