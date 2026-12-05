using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMusicBeatTypeByBeatType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_musicbeattype.db";

	private const string FILE = "k.可视化编辑/c.Csv/y.音乐节拍配置/*.csv*";

	private const string TABLE = "MusicBeatType";

	private const string COMMAND = "select BinData from `MusicBeatType` where BeatType=?";

	private const string KEY_PREFIX = "MusicBeatTypeByBeatType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMusicBeatTypeByBeatType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_musicbeattype.db"),
			("文件", "k.可视化编辑/c.Csv/y.音乐节拍配置/*.csv*"),
			("表名", "MusicBeatType"),
			("语句", "select BinData from `MusicBeatType` where BeatType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_musicbeattype.db", "select BinData from `MusicBeatType` where BeatType=?");
	}

	public static MusicBeatType? GetConfig(string p0BeatType, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("MusicBeatTypeByBeatType#" + p0BeatType);
			if (configBuffer != null)
			{
				return MusicBeatType.GetRootAsMusicBeatType(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BeatType", (object)p0BeatType));
		if (!ConfigCommon.BindString(HandleId, 1, p0BeatType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MusicBeatType rootAsMusicBeatType = MusicBeatType.GetRootAsMusicBeatType(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("MusicBeatTypeByBeatType#" + p0BeatType, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMusicBeatType;
	}
}
