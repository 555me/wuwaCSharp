using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDiceGameGalleryByCategoryId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dicegame.db";

	private const string FILE = "t.骰子玩法_局外.xlsx";

	private const string TABLE = "DiceGameGallery";

	private const string COMMAND = "select BinData from `DiceGameGallery` where CategoryId=?";

	private const string KEY_PREFIX = "DiceGameGalleryByCategoryId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDiceGameGalleryByCategoryId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dicegame.db"),
			("文件", "t.骰子玩法_局外.xlsx"),
			("表名", "DiceGameGallery"),
			("语句", "select BinData from `DiceGameGallery` where CategoryId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dicegame.db", "select BinData from `DiceGameGallery` where CategoryId=?");
	}

	public static DiceGameGallery? GetConfig(int p0CategoryId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"DiceGameGalleryByCategoryId"}#{p0CategoryId}");
			if (configBuffer != null)
			{
				return DiceGameGallery.GetRootAsDiceGameGallery(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("CategoryId", (object)p0CategoryId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0CategoryId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		byte[] array = null;
		bool flag;
		(flag, array) = ConfigCommon.GetValue(HandleId, 0, (LogList<(string, object)>)(object)LogPair);
		if (!flag)
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		ByteBuffer val = new ByteBuffer(array);
		DiceGameGallery rootAsDiceGameGallery = DiceGameGallery.GetRootAsDiceGameGallery(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"DiceGameGalleryByCategoryId"}#{p0CategoryId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsDiceGameGallery;
	}
}
