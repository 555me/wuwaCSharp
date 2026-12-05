using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPackageCapacityAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_bag.db";

	private const string FILE = "b.背包.xlsx";

	private const string TABLE = "PackageCapacity";

	private const string COMMAND = "select BinData from `PackageCapacity`";

	private const string KEY_PREFIX = "PackageCapacityAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPackageCapacityAll()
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
			("语句", "select BinData from `PackageCapacity`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_bag.db", "select BinData from `PackageCapacity`");
	}

	public static IReadOnlyList<PackageCapacity>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PackageCapacity> readOnlyList = (IReadOnlyList<PackageCapacity>)ConfigCommon.GetConfig("PackageCapacityAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PackageCapacity> list = new List<PackageCapacity>();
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
			PackageCapacity rootAsPackageCapacity = PackageCapacity.GetRootAsPackageCapacity(new ByteBuffer(array));
			list.Add(rootAsPackageCapacity);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PackageCapacityAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
