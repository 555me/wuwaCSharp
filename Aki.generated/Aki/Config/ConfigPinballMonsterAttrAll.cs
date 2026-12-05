using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPinballMonsterAttrAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_pinballbattle.db";

	private const string FILE = "x.星弹奇游_怪物.xlsx";

	private const string TABLE = "PinballMonsterAttr";

	private const string COMMAND = "select BinData from `PinballMonsterAttr`";

	private const string KEY_PREFIX = "PinballMonsterAttrAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPinballMonsterAttrAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_pinballbattle.db"),
			("文件", "x.星弹奇游_怪物.xlsx"),
			("表名", "PinballMonsterAttr"),
			("语句", "select BinData from `PinballMonsterAttr`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_pinballbattle.db", "select BinData from `PinballMonsterAttr`");
	}

	public static IReadOnlyList<PinballMonsterAttr>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PinballMonsterAttr> readOnlyList = (IReadOnlyList<PinballMonsterAttr>)ConfigCommon.GetConfig("PinballMonsterAttrAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PinballMonsterAttr> list = new List<PinballMonsterAttr>();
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
			PinballMonsterAttr rootAsPinballMonsterAttr = PinballMonsterAttr.GetRootAsPinballMonsterAttr(new ByteBuffer(array));
			list.Add(rootAsPinballMonsterAttr);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PinballMonsterAttrAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
