using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoverRogueRoomTypeByEnterEntityId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roverlike.db";

	private const string FILE = "f.俯视肉鸽_关卡.xlsx";

	private const string TABLE = "RoverRogueRoomType";

	private const string COMMAND = "select BinData from `RoverRogueRoomType` where EnterEntityId=?";

	private const string KEY_PREFIX = "RoverRogueRoomTypeByEnterEntityId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoverRogueRoomTypeByEnterEntityId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roverlike.db"),
			("文件", "f.俯视肉鸽_关卡.xlsx"),
			("表名", "RoverRogueRoomType"),
			("语句", "select BinData from `RoverRogueRoomType` where EnterEntityId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roverlike.db", "select BinData from `RoverRogueRoomType` where EnterEntityId=?");
	}

	public static RoverRogueRoomType? GetConfig(int p0EnterEntityId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoverRogueRoomTypeByEnterEntityId"}#{p0EnterEntityId}");
			if (configBuffer != null)
			{
				return RoverRogueRoomType.GetRootAsRoverRogueRoomType(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("EnterEntityId", (object)p0EnterEntityId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0EnterEntityId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoverRogueRoomType rootAsRoverRogueRoomType = RoverRogueRoomType.GetRootAsRoverRogueRoomType(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoverRogueRoomTypeByEnterEntityId"}#{p0EnterEntityId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoverRogueRoomType;
	}
}
