using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPackageCapacityByPackageId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bag.db";

	private const string FILE = "b.背包.xlsx";

	private const string TABLE = "PackageCapacity";

	private const string COMMAND = "select BinData from `PackageCapacity` where PackageId=?";

	private const string KEY_PREFIX = "PackageCapacityByPackageId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPackageCapacityByPackageId()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_bag.db"),
			("文件", "b.背包.xlsx"),
			("表名", "PackageCapacity"),
			("语句", "select BinData from `PackageCapacity` where PackageId=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bag.db", "select BinData from `PackageCapacity` where PackageId=?");
	}

	public static PackageCapacity? GetConfig(int p0PackageId, bool useCache = true)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			ByteBuffer configBuffer = ConfigCommon.GetConfigBuffer($"{"PackageCapacityByPackageId"}#{p0PackageId}");
			if (configBuffer != null)
			{
				return PackageCapacity.GetRootAsPackageCapacity(configBuffer);
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("PackageId", (object)p0PackageId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0PackageId, (LogList<(string, object)>)(object)LogPair) || ConfigCommon.Step(HandleId, true, (LogList<(string, object)>)(object)LogPair) <= 0)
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
		PackageCapacity rootAsPackageCapacity = PackageCapacity.GetRootAsPackageCapacity(val);
		if (useCache)
		{
			ConfigCommon.SaveConfigBuffer($"{"PackageCapacityByPackageId"}#{p0PackageId}", val, 1);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return rootAsPackageCapacity;
	}
}
