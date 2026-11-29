using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigInteractDataByGuid : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_interactdata.db";

	private const string FILE = "UniverseEditor/InteractOption/InteractOption.csv";

	private const string TABLE = "InteractData";

	private const string COMMAND = "select BinData from `InteractData` where Guid=?";

	private const string KEY_PREFIX = "InteractDataByGuid";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigInteractDataByGuid()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_interactdata.db"),
			("文件", "UniverseEditor/InteractOption/InteractOption.csv"),
			("表名", "InteractData"),
			("语句", "select BinData from `InteractData` where Guid=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_interactdata.db", "select BinData from `InteractData` where Guid=?");
	}

	public static InteractData? GetConfig(string p0Guid, bool useCache = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer("InteractDataByGuid#" + p0Guid);
			if (configBuffer != null)
			{
				return InteractData.GetRootAsInteractData(configBuffer);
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
		InteractData rootAsInteractData = InteractData.GetRootAsInteractData(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer("InteractDataByGuid#" + p0Guid, val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsInteractData;
	}
}
