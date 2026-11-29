using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBubbleDataByActionGuid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bubbledata.db";

	private const string FILE = "UniverseEditor/BubbleConfig/BubbleConfig.csv";

	private const string TABLE = "BubbleData";

	private const string COMMAND = "select BinData from `BubbleData` where ActionGuid=?";

	private const string KEY_PREFIX = "BubbleDataByActionGuid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBubbleDataByActionGuid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_bubbledata.db"),
			("文件", "UniverseEditor/BubbleConfig/BubbleConfig.csv"),
			("表名", "BubbleData"),
			("语句", "select BinData from `BubbleData` where ActionGuid=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bubbledata.db", "select BinData from `BubbleData` where ActionGuid=?");
	}

	public static BubbleData? GetConfig(string p0ActionGuid, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("BubbleDataByActionGuid#" + p0ActionGuid);
			if (configBuffer != null)
			{
				return BubbleData.GetRootAsBubbleData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ActionGuid", (object)p0ActionGuid));
		if (!ConfigCommon.BindString(HandleId, 1, p0ActionGuid, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		BubbleData rootAsBubbleData = BubbleData.GetRootAsBubbleData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("BubbleDataByActionGuid#" + p0ActionGuid, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsBubbleData;
	}
}
