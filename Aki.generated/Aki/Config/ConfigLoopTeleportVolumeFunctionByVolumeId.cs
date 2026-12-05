using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigLoopTeleportVolumeFunctionByVolumeId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_loopteleportvolumefunction.db";

	private const string FILE = "k.可视化编辑/c.Csv/c.循环传送Volume功能/*.csv*";

	private const string TABLE = "LoopTeleportVolumeFunction";

	private const string COMMAND = "select BinData from `LoopTeleportVolumeFunction` where VolumeId = ?";

	private const string KEY_PREFIX = "LoopTeleportVolumeFunctionByVolumeId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigLoopTeleportVolumeFunctionByVolumeId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_loopteleportvolumefunction.db"),
			("文件", "k.可视化编辑/c.Csv/c.循环传送Volume功能/*.csv*"),
			("表名", "LoopTeleportVolumeFunction"),
			("语句", "select BinData from `LoopTeleportVolumeFunction` where VolumeId = ?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_loopteleportvolumefunction.db", "select BinData from `LoopTeleportVolumeFunction` where VolumeId = ?");
	}

	public static IReadOnlyList<LoopTeleportVolumeFunction>? GetConfigList(int p0VolumeId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<LoopTeleportVolumeFunction> readOnlyList = (IReadOnlyList<LoopTeleportVolumeFunction>)ConfigCommon.GetConfig($"{"LoopTeleportVolumeFunctionByVolumeId"}#{p0VolumeId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("VolumeId", (object)p0VolumeId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0VolumeId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<LoopTeleportVolumeFunction> list = new List<LoopTeleportVolumeFunction>();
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
			LoopTeleportVolumeFunction rootAsLoopTeleportVolumeFunction = LoopTeleportVolumeFunction.GetRootAsLoopTeleportVolumeFunction(new ByteBuffer(array));
			list.Add(rootAsLoopTeleportVolumeFunction);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"LoopTeleportVolumeFunctionByVolumeId"}#{p0VolumeId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
