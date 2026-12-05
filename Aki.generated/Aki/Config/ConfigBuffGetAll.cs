using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBuffGetAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_buff.db";

	private const string FILE = "b.Buff.xlsx";

	private const string TABLE = "Buff";

	private const string COMMAND = "select BinData from `Buff`";

	private const string KEY_PREFIX = "BuffGetAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBuffGetAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_buff.db"),
			("文件", "b.Buff.xlsx"),
			("表名", "Buff"),
			("语句", "select BinData from `Buff`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_buff.db", "select BinData from `Buff`");
	}

	public static IReadOnlyList<Buff>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<Buff> readOnlyList = (IReadOnlyList<Buff>)ConfigCommon.GetConfig("BuffGetAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<Buff> list = new List<Buff>();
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
			Buff rootAsBuff = Buff.GetRootAsBuff(new ByteBuffer(array));
			list.Add(rootAsBuff);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BuffGetAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
