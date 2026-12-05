using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFloroRanchBuffAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_flororanchbuff.db";

	private const string FILE = "f.弗洛洛牧场_buff.xlsx";

	private const string TABLE = "FloroRanchBuff";

	private const string COMMAND = "select BinData from `FloroRanchBuff`";

	private const string KEY_PREFIX = "FloroRanchBuffAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFloroRanchBuffAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_flororanchbuff.db"),
			("文件", "f.弗洛洛牧场_buff.xlsx"),
			("表名", "FloroRanchBuff"),
			("语句", "select BinData from `FloroRanchBuff`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_flororanchbuff.db", "select BinData from `FloroRanchBuff`");
	}

	public static IReadOnlyList<FloroRanchBuff>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FloroRanchBuff> readOnlyList = (IReadOnlyList<FloroRanchBuff>)ConfigCommon.GetConfig("FloroRanchBuffAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FloroRanchBuff> list = new List<FloroRanchBuff>();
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
			FloroRanchBuff rootAsFloroRanchBuff = FloroRanchBuff.GetRootAsFloroRanchBuff(new ByteBuffer(array));
			list.Add(rootAsFloroRanchBuff);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FloroRanchBuffAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
