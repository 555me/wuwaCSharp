using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigRoleDevTypeManageByItemType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_roledev.db";

	private const string FILE = "g.共鸣者培养计划.xlsx";

	private const string TABLE = "RoleDevTypeManage";

	private const string COMMAND = "select BinData from `RoleDevTypeManage` where ItemType=?";

	private const string KEY_PREFIX = "RoleDevTypeManageByItemType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigRoleDevTypeManageByItemType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_roledev.db"),
			("文件", "g.共鸣者培养计划.xlsx"),
			("表名", "RoleDevTypeManage"),
			("语句", "select BinData from `RoleDevTypeManage` where ItemType=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_roledev.db", "select BinData from `RoleDevTypeManage` where ItemType=?");
	}

	public static RoleDevTypeManage? GetConfig(int p0ItemType, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"RoleDevTypeManageByItemType"}#{p0ItemType}");
			if (configBuffer != null)
			{
				return RoleDevTypeManage.GetRootAsRoleDevTypeManage(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("ItemType", (object)p0ItemType));
		if (!ConfigCommon.BindInt(HandleId, 1, p0ItemType, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		RoleDevTypeManage rootAsRoleDevTypeManage = RoleDevTypeManage.GetRootAsRoleDevTypeManage(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"RoleDevTypeManageByItemType"}#{p0ItemType}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsRoleDevTypeManage;
	}
}
