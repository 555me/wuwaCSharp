using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFightPhotoFrameStyleAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fightphotooption.db";

	private const string FILE = "z.战斗拍照模板.xlsx";

	private const string TABLE = "FightPhotoFrameStyle";

	private const string COMMAND = "select BinData from `FightPhotoFrameStyle`";

	private const string KEY_PREFIX = "FightPhotoFrameStyleAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFightPhotoFrameStyleAll()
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
			("表名", "FightPhotoFrameStyle"),
			("语句", "select BinData from `FightPhotoFrameStyle`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fightphotooption.db", "select BinData from `FightPhotoFrameStyle`");
	}

	public static IReadOnlyList<FightPhotoFrameStyle>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FightPhotoFrameStyle> readOnlyList = (IReadOnlyList<FightPhotoFrameStyle>)ConfigCommon.GetConfig("FightPhotoFrameStyleAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<FightPhotoFrameStyle> list = new List<FightPhotoFrameStyle>();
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
			FightPhotoFrameStyle rootAsFightPhotoFrameStyle = FightPhotoFrameStyle.GetRootAsFightPhotoFrameStyle(new ByteBuffer(array));
			list.Add(rootAsFightPhotoFrameStyle);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("FightPhotoFrameStyleAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
