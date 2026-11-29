using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMotorOnlineRoleSkinByRoleSkinId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db.onlinemotor.db";

	private const string FILE = "l.联机摩托跑酷.xlsx";

	private const string TABLE = "MotorOnlineRoleSkin";

	private const string COMMAND = "select BinData from `MotorOnlineRoleSkin` where RoleSkinId=?";

	private const string KEY_PREFIX = "MotorOnlineRoleSkinByRoleSkinId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMotorOnlineRoleSkinByRoleSkinId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db.onlinemotor.db"),
			("文件", "l.联机摩托跑酷.xlsx"),
			("表名", "MotorOnlineRoleSkin"),
			("语句", "select BinData from `MotorOnlineRoleSkin` where RoleSkinId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db.onlinemotor.db", "select BinData from `MotorOnlineRoleSkin` where RoleSkinId=?");
	}

	public static MotorOnlineRoleSkin? GetConfig(int p0RoleSkinId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"MotorOnlineRoleSkinByRoleSkinId"}#{p0RoleSkinId}");
			if (configBuffer != null)
			{
				return MotorOnlineRoleSkin.GetRootAsMotorOnlineRoleSkin(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleSkinId", (object)p0RoleSkinId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleSkinId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		MotorOnlineRoleSkin rootAsMotorOnlineRoleSkin = MotorOnlineRoleSkin.GetRootAsMotorOnlineRoleSkin(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"MotorOnlineRoleSkinByRoleSkinId"}#{p0RoleSkinId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsMotorOnlineRoleSkin;
	}
}
