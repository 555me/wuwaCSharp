using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMoraleAreaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moraleplay.db";

	private const string FILE = "c.插旗玩法.xlsx";

	private const string TABLE = "MoraleArea";

	private const string COMMAND = "select BinData from `MoraleArea`";

	private const string KEY_PREFIX = "MoraleAreaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMoraleAreaAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moraleplay.db"),
			("文件", "c.插旗玩法.xlsx"),
			("表名", "MoraleArea"),
			("语句", "select BinData from `MoraleArea`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moraleplay.db", "select BinData from `MoraleArea`");
	}

	public static IReadOnlyList<MoraleArea>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MoraleArea> readOnlyList = (IReadOnlyList<MoraleArea>)ConfigCommon.GetConfig("MoraleAreaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MoraleArea> list = new List<MoraleArea>();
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
			MoraleArea rootAsMoraleArea = MoraleArea.GetRootAsMoraleArea(new ByteBuffer(array));
			list.Add(rootAsMoraleArea);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MoraleAreaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
