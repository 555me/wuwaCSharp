using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigQualityInfoAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_item.db";

	private const string FILE = "d.道具.xlsx";

	private const string TABLE = "QualityInfo";

	private const string COMMAND = "select BinData from `QualityInfo`";

	private const string KEY_PREFIX = "QualityInfoAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigQualityInfoAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_item.db"),
			("文件", "d.道具.xlsx"),
			("表名", "QualityInfo"),
			("语句", "select BinData from `QualityInfo`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_item.db", "select BinData from `QualityInfo`");
	}

	public static IReadOnlyList<QualityInfo>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<QualityInfo> readOnlyList = (IReadOnlyList<QualityInfo>)ConfigCommon.GetConfig("QualityInfoAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<QualityInfo> list = new List<QualityInfo>();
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
			QualityInfo rootAsQualityInfo = QualityInfo.GetRootAsQualityInfo(new ByteBuffer(array));
			list.Add(rootAsQualityInfo);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("QualityInfoAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
