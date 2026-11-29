using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrainRoleDialogByRoleIdAndTrainType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_moonchasing.db";

	private const string FILE = "z.追月节.xlsx";

	private const string TABLE = "TrainRoleDialog";

	private const string COMMAND = "select BinData from `TrainRoleDialog` where RoleId=? AND TrainType=?";

	private const string KEY_PREFIX = "TrainRoleDialogByRoleIdAndTrainType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrainRoleDialogByRoleIdAndTrainType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_moonchasing.db"),
			("文件", "z.追月节.xlsx"),
			("表名", "TrainRoleDialog"),
			("语句", "select BinData from `TrainRoleDialog` where RoleId=? AND TrainType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_moonchasing.db", "select BinData from `TrainRoleDialog` where RoleId=? AND TrainType=?");
	}

	public static TrainRoleDialog? GetConfig(int p0RoleId, int p1TrainType, bool useCache = true)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"TrainRoleDialogByRoleIdAndTrainType"}#{p0RoleId}#{p1TrainType}");
			if (configBuffer != null)
			{
				return TrainRoleDialog.GetRootAsTrainRoleDialog(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RoleId", (object)p0RoleId));
		((List<(string, object)>)(object)LogPair).Add(("TrainType", (object)p1TrainType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RoleId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1TrainType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		TrainRoleDialog rootAsTrainRoleDialog = TrainRoleDialog.GetRootAsTrainRoleDialog(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"TrainRoleDialogByRoleIdAndTrainType"}#{p0RoleId}#{p1TrainType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsTrainRoleDialog;
	}
}
