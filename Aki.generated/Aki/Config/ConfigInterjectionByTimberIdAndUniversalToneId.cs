using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInterjectionByTimberIdAndUniversalToneId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_audio_interjection.db";

	private const string FILE = "k.可视化编辑/c.Csv/y.音频/y.音色语音事件映射/*.csv*";

	private const string TABLE = "Interjection";

	private const string COMMAND = "select BinData from `Interjection` where TimberId = ? AND UniversalToneId = ?";

	private const string KEY_PREFIX = "InterjectionByTimberIdAndUniversalToneId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInterjectionByTimberIdAndUniversalToneId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_audio_interjection.db"),
			("文件", "k.可视化编辑/c.Csv/y.音频/y.音色语音事件映射/*.csv*"),
			("表名", "Interjection"),
			("语句", "select BinData from `Interjection` where TimberId = ? AND UniversalToneId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_audio_interjection.db", "select BinData from `Interjection` where TimberId = ? AND UniversalToneId = ?");
	}

	public static Interjection? GetConfig(int p0TimberId, int p1UniversalToneId, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"InterjectionByTimberIdAndUniversalToneId"}#{p0TimberId}#{p1UniversalToneId}");
			if (configBuffer != null)
			{
				return Interjection.GetRootAsInterjection(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TimberId", (object)p0TimberId));
		((List<(string, object)>)(object)LogPair).Add(("UniversalToneId", (object)p1UniversalToneId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TimberId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1UniversalToneId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		Interjection rootAsInterjection = Interjection.GetRootAsInterjection(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"InterjectionByTimberIdAndUniversalToneId"}#{p0TimberId}#{p1UniversalToneId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInterjection;
	}
}
