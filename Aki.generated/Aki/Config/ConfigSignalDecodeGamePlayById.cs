using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigSignalDecodeGamePlayById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_signaldecodegameplay.db";

	private const string FILE = "k.可视化编辑/c.Csv/x.信号破译玩法配置/*.csv*";

	private const string TABLE = "SignalDecodeGamePlay";

	private const string COMMAND = "select BinData from `SignalDecodeGamePlay` where Id=?";

	private const string KEY_PREFIX = "SignalDecodeGamePlayById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigSignalDecodeGamePlayById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_signaldecodegameplay.db"),
			("文件", "k.可视化编辑/c.Csv/x.信号破译玩法配置/*.csv*"),
			("表名", "SignalDecodeGamePlay"),
			("语句", "select BinData from `SignalDecodeGamePlay` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_signaldecodegameplay.db", "select BinData from `SignalDecodeGamePlay` where Id=?");
	}

	public static SignalDecodeGamePlay? GetConfig(string p0Id, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("SignalDecodeGamePlayById#" + p0Id);
			if (configBuffer != null)
			{
				return SignalDecodeGamePlay.GetRootAsSignalDecodeGamePlay(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Id", (object)p0Id));
		if (!ConfigCommon.BindString(HandleId, 1, p0Id, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		SignalDecodeGamePlay rootAsSignalDecodeGamePlay = SignalDecodeGamePlay.GetRootAsSignalDecodeGamePlay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("SignalDecodeGamePlayById#" + p0Id, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsSignalDecodeGamePlay;
	}
}
