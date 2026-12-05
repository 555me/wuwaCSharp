using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInfrPhoneMessageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_infrastructure.db";

	private const string FILE = "j.基建_档案馆.xlsx";

	private const string TABLE = "InfrPhoneMessage";

	private const string COMMAND = "select BinData from `InfrPhoneMessage`";

	private const string KEY_PREFIX = "InfrPhoneMessageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInfrPhoneMessageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_infrastructure.db"),
			("文件", "j.基建_档案馆.xlsx"),
			("表名", "InfrPhoneMessage"),
			("语句", "select BinData from `InfrPhoneMessage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_infrastructure.db", "select BinData from `InfrPhoneMessage`");
	}

	public static IReadOnlyList<InfrPhoneMessage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<InfrPhoneMessage> readOnlyList = (IReadOnlyList<InfrPhoneMessage>)ConfigCommon.GetConfig("InfrPhoneMessageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<InfrPhoneMessage> list = new List<InfrPhoneMessage>();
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
			InfrPhoneMessage rootAsInfrPhoneMessage = InfrPhoneMessage.GetRootAsInfrPhoneMessage(new ByteBuffer(array));
			list.Add(rootAsInfrPhoneMessage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("InfrPhoneMessageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
