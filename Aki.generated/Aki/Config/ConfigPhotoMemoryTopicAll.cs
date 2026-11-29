using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotoMemoryTopicAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fragmentmemory.db";

	private const string FILE = "j.记忆手册.xlsx";

	private const string TABLE = "PhotoMemoryTopic";

	private const string COMMAND = "select BinData from `PhotoMemoryTopic`";

	private const string KEY_PREFIX = "PhotoMemoryTopicAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotoMemoryTopicAll()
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
			("表名", "PhotoMemoryTopic"),
			("语句", "select BinData from `PhotoMemoryTopic`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fragmentmemory.db", "select BinData from `PhotoMemoryTopic`");
	}

	public static IReadOnlyList<PhotoMemoryTopic>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotoMemoryTopic> readOnlyList = (IReadOnlyList<PhotoMemoryTopic>)ConfigCommon.GetConfig("PhotoMemoryTopicAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotoMemoryTopic> list = new List<PhotoMemoryTopic>();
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
			PhotoMemoryTopic rootAsPhotoMemoryTopic = PhotoMemoryTopic.GetRootAsPhotoMemoryTopic(new ByteBuffer(array));
			list.Add(rootAsPhotoMemoryTopic);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotoMemoryTopicAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
