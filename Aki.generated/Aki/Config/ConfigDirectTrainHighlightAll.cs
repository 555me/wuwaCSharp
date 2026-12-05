using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDirectTrainHighlightAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_directtrain.db";

	private const string FILE = "j.剧情直通车活动.xlsx";

	private const string TABLE = "DirectTrainHighlight";

	private const string COMMAND = "select BinData from `DirectTrainHighlight`";

	private const string KEY_PREFIX = "DirectTrainHighlightAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDirectTrainHighlightAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_directtrain.db"),
			("文件", "j.剧情直通车活动.xlsx"),
			("表名", "DirectTrainHighlight"),
			("语句", "select BinData from `DirectTrainHighlight`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_directtrain.db", "select BinData from `DirectTrainHighlight`");
	}

	public static IReadOnlyList<DirectTrainHighlight>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DirectTrainHighlight> readOnlyList = (IReadOnlyList<DirectTrainHighlight>)ConfigCommon.GetConfig("DirectTrainHighlightAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DirectTrainHighlight> list = new List<DirectTrainHighlight>();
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
			DirectTrainHighlight rootAsDirectTrainHighlight = DirectTrainHighlight.GetRootAsDirectTrainHighlight(new ByteBuffer(array));
			list.Add(rootAsDirectTrainHighlight);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DirectTrainHighlightAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
