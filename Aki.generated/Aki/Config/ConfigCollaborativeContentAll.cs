using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCollaborativeContentAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_collaborativecontent.db";

	private const string FILE = "l.联动内容.xlsx";

	private const string TABLE = "CollaborativeContent";

	private const string COMMAND = "select BinData from `CollaborativeContent`";

	private const string KEY_PREFIX = "CollaborativeContentAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCollaborativeContentAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_collaborativecontent.db"),
			("文件", "l.联动内容.xlsx"),
			("表名", "CollaborativeContent"),
			("语句", "select BinData from `CollaborativeContent`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_collaborativecontent.db", "select BinData from `CollaborativeContent`");
	}

	public static IReadOnlyList<CollaborativeContent>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CollaborativeContent> readOnlyList = (IReadOnlyList<CollaborativeContent>)ConfigCommon.GetConfig("CollaborativeContentAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CollaborativeContent> list = new List<CollaborativeContent>();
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
			CollaborativeContent rootAsCollaborativeContent = CollaborativeContent.GetRootAsCollaborativeContent(new ByteBuffer(array));
			list.Add(rootAsCollaborativeContent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CollaborativeContentAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
