using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhotographHandBookAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_handbook.db";

	private const string FILE = "t.图鉴系统.xlsx";

	private const string TABLE = "PhotographHandBook";

	private const string COMMAND = "select BinData from `PhotographHandBook`";

	private const string KEY_PREFIX = "PhotographHandBookAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhotographHandBookAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_handbook.db"),
			("文件", "t.图鉴系统.xlsx"),
			("表名", "PhotographHandBook"),
			("语句", "select BinData from `PhotographHandBook`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_handbook.db", "select BinData from `PhotographHandBook`");
	}

	public static IReadOnlyList<PhotographHandBook>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhotographHandBook> readOnlyList = (IReadOnlyList<PhotographHandBook>)ConfigCommon.GetConfig("PhotographHandBookAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhotographHandBook> list = new List<PhotographHandBook>();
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
			PhotographHandBook rootAsPhotographHandBook = PhotographHandBook.GetRootAsPhotographHandBook(new ByteBuffer(array));
			list.Add(rootAsPhotographHandBook);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhotographHandBookAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
