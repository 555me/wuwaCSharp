using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigNewPlayerSupV2TrialByTrialRoleGroupId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_newplayersupportactivityv2.db";

	private const string FILE = "x.新玩家助力活动V2.xlsx";

	private const string TABLE = "NewPlayerSupV2Trial";

	private const string COMMAND = "select BinData from `NewPlayerSupV2Trial` where TrialRoleGroupId=?";

	private const string KEY_PREFIX = "NewPlayerSupV2TrialByTrialRoleGroupId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigNewPlayerSupV2TrialByTrialRoleGroupId()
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
			("语句", "select BinData from `NewPlayerSupV2Trial` where TrialRoleGroupId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_newplayersupportactivityv2.db", "select BinData from `NewPlayerSupV2Trial` where TrialRoleGroupId=?");
	}

	public static NewPlayerSupV2Trial? GetConfig(int p0TrialRoleGroupId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"NewPlayerSupV2TrialByTrialRoleGroupId"}#{p0TrialRoleGroupId}");
			if (configBuffer != null)
			{
				return NewPlayerSupV2Trial.GetRootAsNewPlayerSupV2Trial(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TrialRoleGroupId", (object)p0TrialRoleGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TrialRoleGroupId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
			ConfigCommon.SaveConfigBuffer($"{"NewPlayerSupV2TrialByTrialRoleGroupId"}#{p0TrialRoleGroupId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsNewPlayerSupV2Trial;
	}

	public static IReadOnlyList<NewPlayerSupV2Trial>? GetConfigList(int p0TrialRoleGroupId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<NewPlayerSupV2Trial> readOnlyList = (IReadOnlyList<NewPlayerSupV2Trial>)ConfigCommon.GetConfig($"{"NewPlayerSupV2TrialByTrialRoleGroupId"}#{p0TrialRoleGroupId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("TrialRoleGroupId", (object)p0TrialRoleGroupId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0TrialRoleGroupId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<NewPlayerSupV2Trial> list = new List<NewPlayerSupV2Trial>();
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
			NewPlayerSupV2Trial rootAsNewPlayerSupV2Trial = NewPlayerSupV2Trial.GetRootAsNewPlayerSupV2Trial(new ByteBuffer(array));
			list.Add(rootAsNewPlayerSupV2Trial);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"NewPlayerSupV2TrialByTrialRoleGroupId"}#{p0TrialRoleGroupId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
