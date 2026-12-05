using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoBrawlItemSubTypeAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangobrawl.db";

	private const string FILE = "t.团子乱斗外围.xlsx";

	private const string TABLE = "DangoBrawlItemSubType";

	private const string COMMAND = "select BinData from `DangoBrawlItemSubType`";

	private const string KEY_PREFIX = "DangoBrawlItemSubTypeAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoBrawlItemSubTypeAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangobrawl.db"),
			("文件", "t.团子乱斗外围.xlsx"),
			("表名", "DangoBrawlItemSubType"),
			("语句", "select BinData from `DangoBrawlItemSubType`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangobrawl.db", "select BinData from `DangoBrawlItemSubType`");
	}

	public static IReadOnlyList<DangoBrawlItemSubType>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoBrawlItemSubType> readOnlyList = (IReadOnlyList<DangoBrawlItemSubType>)ConfigCommon.GetConfig("DangoBrawlItemSubTypeAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DangoBrawlItemSubType> list = new List<DangoBrawlItemSubType>();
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
			DangoBrawlItemSubType rootAsDangoBrawlItemSubType = DangoBrawlItemSubType.GetRootAsDangoBrawlItemSubType(new ByteBuffer(array));
			list.Add(rootAsDangoBrawlItemSubType);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DangoBrawlItemSubTypeAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
