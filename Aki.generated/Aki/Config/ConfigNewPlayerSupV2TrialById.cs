using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewPlayerSupV2TrialById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newplayersupportactivityv2.db";

	private const string FILE = "x.新玩家助力活动V2.xlsx";

	private const string TABLE = "NewPlayerSupV2Trial";

	private const string COMMAND = "select BinData from `NewPlayerSupV2Trial` where Id=?";

	private const string KEY_PREFIX = "NewPlayerSupV2TrialById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewPlayerSupV2TrialById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_newplayersupportactivityv2.db"),
			("文件", "x.新玩家助力活动V2.xlsx"),
			("表名", "NewPlayerSupV2Trial"),
			("语句", "select BinData from `NewPlayerSupV2Trial` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newplayersupportactivityv2.db", "select BinData from `NewPlayerSupV2Trial` where Id=?");
	}

	public static NewPlayerSupV2Trial? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"NewPlayerSupV2TrialById"}#{p0Id}");
			if (configBuffer != null)
			{
				return NewPlayerSupV2Trial.GetRootAsNewPlayerSupV2Trial(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		NewPlayerSupV2Trial rootAsNewPlayerSupV2Trial = NewPlayerSupV2Trial.GetRootAsNewPlayerSupV2Trial(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"NewPlayerSupV2TrialById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsNewPlayerSupV2Trial;
	}
}
