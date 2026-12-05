using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFightPhotoTabAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fightphotooption.db";

	private const string FILE = "z.战斗拍照模板.xlsx";

	private const string TABLE = "FightPhotoTab";

	private const string COMMAND = "select BinData from `FightPhotoTab`";

	private const string KEY_PREFIX = "FightPhotoTabAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFightPhotoTabAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fightphotooption.db"),
			("文件", "z.战斗拍照模板.xlsx"),
			("表名", "FightPhotoTab"),
			("语句", "select BinData from `FightPhotoTab`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fightphotooption.db", "select BinData from `FightPhotoTab`");
	}

	public static IReadOnlyList<FightPhotoTab>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FightPhotoTab> readOnlyList = (IReadOnlyList<FightPhotoTab>)ConfigCommon.GetConfig("FightPhotoTabAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FightPhotoTab> list = new List<FightPhotoTab>();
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
			FightPhotoTab rootAsFightPhotoTab = FightPhotoTab.GetRootAsFightPhotoTab(new ByteBuffer(array));
			list.Add(rootAsFightPhotoTab);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FightPhotoTabAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
