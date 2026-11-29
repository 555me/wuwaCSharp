using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigEntityOwnerDataByGuid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_entityownerdata.db";

	private const string FILE = "UniverseEditor/EntityOwnerConfig/EntityOwner.csv";

	private const string TABLE = "EntityOwnerData";

	private const string COMMAND = "select BinData from `EntityOwnerData` where Guid=?";

	private const string KEY_PREFIX = "EntityOwnerDataByGuid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigEntityOwnerDataByGuid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_entityownerdata.db"),
			("文件", "UniverseEditor/EntityOwnerConfig/EntityOwner.csv"),
			("表名", "EntityOwnerData"),
			("语句", "select BinData from `EntityOwnerData` where Guid=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_entityownerdata.db", "select BinData from `EntityOwnerData` where Guid=?");
	}

	public static EntityOwnerData? GetConfig(string p0Guid, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("EntityOwnerDataByGuid#" + p0Guid);
			if (configBuffer != null)
			{
				return EntityOwnerData.GetRootAsEntityOwnerData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Guid", (object)p0Guid));
		if (!ConfigCommon.BindString(HandleId, 1, p0Guid, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, false, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		EntityOwnerData rootAsEntityOwnerData = EntityOwnerData.GetRootAsEntityOwnerData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("EntityOwnerDataByGuid#" + p0Guid, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsEntityOwnerData;
	}
}
