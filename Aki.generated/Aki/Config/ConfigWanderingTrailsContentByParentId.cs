using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigWanderingTrailsContentByParentId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_wanderingtrails.db";

	private const string FILE = "p.漂泊行迹.xlsx";

	private const string TABLE = "WanderingTrailsContent";

	private const string COMMAND = "select BinData from `WanderingTrailsContent` where ParentId=?";

	private const string KEY_PREFIX = "WanderingTrailsContentByParentId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigWanderingTrailsContentByParentId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_wanderingtrails.db"),
			("文件", "p.漂泊行迹.xlsx"),
			("表名", "WanderingTrailsContent"),
			("语句", "select BinData from `WanderingTrailsContent` where ParentId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_wanderingtrails.db", "select BinData from `WanderingTrailsContent` where ParentId=?");
	}

	public static IReadOnlyList<WanderingTrailsContent>? GetConfigList(int p0ParentId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<WanderingTrailsContent> readOnlyList = (IReadOnlyList<WanderingTrailsContent>)ConfigCommon.GetConfig($"{"WanderingTrailsContentByParentId"}#{p0ParentId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ParentId", (object)p0ParentId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ParentId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<WanderingTrailsContent> list = new List<WanderingTrailsContent>();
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
			WanderingTrailsContent rootAsWanderingTrailsContent = WanderingTrailsContent.GetRootAsWanderingTrailsContent(new ByteBuffer(array));
			list.Add(rootAsWanderingTrailsContent);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"WanderingTrailsContentByParentId"}#{p0ParentId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
