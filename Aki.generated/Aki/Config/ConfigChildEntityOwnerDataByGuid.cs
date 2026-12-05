using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigChildEntityOwnerDataByGuid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_childentityownerdata.db";

	private const string FILE = "UniverseEditor/ChildEntityOwnerConfig/ChildEntityOwner.csv";

	private const string TABLE = "ChildEntityOwnerData";

	private const string COMMAND = "select BinData from `ChildEntityOwnerData` where Guid=?";

	private const string KEY_PREFIX = "ChildEntityOwnerDataByGuid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigChildEntityOwnerDataByGuid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_childentityownerdata.db"),
			("文件", "UniverseEditor/ChildEntityOwnerConfig/ChildEntityOwner.csv"),
			("表名", "ChildEntityOwnerData"),
			("语句", "select BinData from `ChildEntityOwnerData` where Guid=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_childentityownerdata.db", "select BinData from `ChildEntityOwnerData` where Guid=?");
	}

	public static ChildEntityOwnerData? GetConfig(string p0Guid, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("ChildEntityOwnerDataByGuid#" + p0Guid);
			if (configBuffer != null)
			{
				return ChildEntityOwnerData.GetRootAsChildEntityOwnerData(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Guid", (object)p0Guid));
		if (!ConfigCommon.BindString(HandleId, 1, p0Guid, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		ChildEntityOwnerData rootAsChildEntityOwnerData = ChildEntityOwnerData.GetRootAsChildEntityOwnerData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("ChildEntityOwnerDataByGuid#" + p0Guid, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsChildEntityOwnerData;
	}
}
