using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigBattleLinkCharacterAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dreamlink.db";

	private const string FILE = "m.梦境链接活动.xlsx";

	private const string TABLE = "BattleLinkCharacter";

	private const string COMMAND = "select BinData from `BattleLinkCharacter`";

	private const string KEY_PREFIX = "BattleLinkCharacterAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigBattleLinkCharacterAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dreamlink.db"),
			("文件", "m.梦境链接活动.xlsx"),
			("表名", "BattleLinkCharacter"),
			("语句", "select BinData from `BattleLinkCharacter`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dreamlink.db", "select BinData from `BattleLinkCharacter`");
	}

	public static IReadOnlyList<BattleLinkCharacter>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<BattleLinkCharacter> readOnlyList = (IReadOnlyList<BattleLinkCharacter>)ConfigCommon.GetConfig("BattleLinkCharacterAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<BattleLinkCharacter> list = new List<BattleLinkCharacter>();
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
			BattleLinkCharacter rootAsBattleLinkCharacter = BattleLinkCharacter.GetRootAsBattleLinkCharacter(new ByteBuffer(array));
			list.Add(rootAsBattleLinkCharacter);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("BattleLinkCharacterAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
