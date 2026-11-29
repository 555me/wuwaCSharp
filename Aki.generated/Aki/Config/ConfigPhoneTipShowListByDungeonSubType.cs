using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhoneTipShowListByDungeonSubType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonemsg.db";

	private const string FILE = "s.手机系统.xlsx";

	private const string TABLE = "PhoneTipShowList";

	private const string COMMAND = "select BinData from `PhoneTipShowList` where DungeonSubType=?";

	private const string KEY_PREFIX = "PhoneTipShowListByDungeonSubType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhoneTipShowListByDungeonSubType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phonemsg.db"),
			("文件", "s.手机系统.xlsx"),
			("表名", "PhoneTipShowList"),
			("语句", "select BinData from `PhoneTipShowList` where DungeonSubType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonemsg.db", "select BinData from `PhoneTipShowList` where DungeonSubType=?");
	}

	public static PhoneTipShowList? GetConfig(int p0DungeonSubType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PhoneTipShowListByDungeonSubType"}#{p0DungeonSubType}");
			if (configBuffer != null)
			{
				return PhoneTipShowList.GetRootAsPhoneTipShowList(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("DungeonSubType", (object)p0DungeonSubType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0DungeonSubType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PhoneTipShowList rootAsPhoneTipShowList = PhoneTipShowList.GetRootAsPhoneTipShowList(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PhoneTipShowListByDungeonSubType"}#{p0DungeonSubType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPhoneTipShowList;
	}
}
