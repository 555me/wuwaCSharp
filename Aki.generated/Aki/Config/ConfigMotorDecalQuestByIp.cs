using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorDecalQuestByIp : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_motorstickerip.db";

	private const string FILE = "m.摩托车贴纸活动.xlsx";

	private const string TABLE = "MotorDecalQuest";

	private const string COMMAND = "select BinData from `MotorDecalQuest` where Ip=?";

	private const string KEY_PREFIX = "MotorDecalQuestByIp";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorDecalQuestByIp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_motorstickerip.db"),
			("文件", "m.摩托车贴纸活动.xlsx"),
			("表名", "MotorDecalQuest"),
			("语句", "select BinData from `MotorDecalQuest` where Ip=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_motorstickerip.db", "select BinData from `MotorDecalQuest` where Ip=?");
	}

	public static IReadOnlyList<MotorDecalQuest>? GetConfigList(int p0Ip, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MotorDecalQuest> readOnlyList = (IReadOnlyList<MotorDecalQuest>)ConfigCommon.GetConfig($"{"MotorDecalQuestByIp"}#{p0Ip}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Ip", (object)p0Ip));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Ip, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MotorDecalQuest> list = new List<MotorDecalQuest>();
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
			MotorDecalQuest rootAsMotorDecalQuest = MotorDecalQuest.GetRootAsMotorDecalQuest(new ByteBuffer(array));
			list.Add(rootAsMotorDecalQuest);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MotorDecalQuestByIp"}#{p0Ip}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
