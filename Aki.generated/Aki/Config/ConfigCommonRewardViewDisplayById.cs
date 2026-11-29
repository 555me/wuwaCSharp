using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCommonRewardViewDisplayById : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rewardui.db";

	private const string FILE = "j.奖励界面表现.xlsx";

	private const string TABLE = "CommonRewardViewDisplay";

	private const string COMMAND = "select BinData from `CommonRewardViewDisplay` where Id=?";

	private const string KEY_PREFIX = "CommonRewardViewDisplayById";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCommonRewardViewDisplayById()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rewardui.db"),
			("文件", "j.奖励界面表现.xlsx"),
			("表名", "CommonRewardViewDisplay"),
			("语句", "select BinData from `CommonRewardViewDisplay` where Id=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rewardui.db", "select BinData from `CommonRewardViewDisplay` where Id=?");
	}

	public static CommonRewardViewDisplay? GetConfig(int p0Id, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"CommonRewardViewDisplayById"}#{p0Id}");
			if (configBuffer != null)
			{
				return CommonRewardViewDisplay.GetRootAsCommonRewardViewDisplay(configBuffer);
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
		CommonRewardViewDisplay rootAsCommonRewardViewDisplay = CommonRewardViewDisplay.GetRootAsCommonRewardViewDisplay(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"CommonRewardViewDisplayById"}#{p0Id}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsCommonRewardViewDisplay;
	}
}
