using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDangoBrawlOccupationAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangobrawl.db";

	private const string FILE = "t.团子乱斗外围.xlsx";

	private const string TABLE = "DangoBrawlOccupation";

	private const string COMMAND = "select BinData from `DangoBrawlOccupation`";

	private const string KEY_PREFIX = "DangoBrawlOccupationAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDangoBrawlOccupationAll()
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
			("表名", "DangoBrawlOccupation"),
			("语句", "select BinData from `DangoBrawlOccupation`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangobrawl.db", "select BinData from `DangoBrawlOccupation`");
	}

	public static IReadOnlyList<DangoBrawlOccupation>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DangoBrawlOccupation> readOnlyList = (IReadOnlyList<DangoBrawlOccupation>)ConfigCommon.GetConfig("DangoBrawlOccupationAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DangoBrawlOccupation> list = new List<DangoBrawlOccupation>();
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
			DangoBrawlOccupation rootAsDangoBrawlOccupation = DangoBrawlOccupation.GetRootAsDangoBrawlOccupation(new ByteBuffer(array));
			list.Add(rootAsDangoBrawlOccupation);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DangoBrawlOccupationAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
