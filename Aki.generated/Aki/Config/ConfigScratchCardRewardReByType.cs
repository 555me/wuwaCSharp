using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigScratchCardRewardReByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_scratchcard.db";

	private const string FILE = "g.刮刮乐.xlsx";

	private const string TABLE = "ScratchCardRewardRe";

	private const string COMMAND = "select BinData from `ScratchCardRewardRe` where RoundId=?";

	private const string KEY_PREFIX = "ScratchCardRewardReByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigScratchCardRewardReByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_scratchcard.db"),
			("文件", "g.刮刮乐.xlsx"),
			("表名", "ScratchCardRewardRe"),
			("语句", "select BinData from `ScratchCardRewardRe` where RoundId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_scratchcard.db", "select BinData from `ScratchCardRewardRe` where RoundId=?");
	}

	public static IReadOnlyList<ScratchCardRewardRe>? GetConfigList(int p0RoundId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<ScratchCardRewardRe> readOnlyList = (IReadOnlyList<ScratchCardRewardRe>)ConfigCommon.GetConfig($"{"ScratchCardRewardReByType"}#{p0RoundId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoundId", (object)p0RoundId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoundId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<ScratchCardRewardRe> list = new List<ScratchCardRewardRe>();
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
			ScratchCardRewardRe rootAsScratchCardRewardRe = ScratchCardRewardRe.GetRootAsScratchCardRewardRe(new ByteBuffer(array));
			list.Add(rootAsScratchCardRewardRe);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"ScratchCardRewardReByType"}#{p0RoundId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
