using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaPropertyGrowthByLv : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_property.db";

	private const string FILE = "s.属性.xlsx";

	private const string TABLE = "MechaPropertyGrowth";

	private const string COMMAND = "select BinData from `MechaPropertyGrowth` where Lv=?";

	private const string KEY_PREFIX = "MechaPropertyGrowthByLv";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaPropertyGrowthByLv()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_property.db"),
			("文件", "s.属性.xlsx"),
			("表名", "MechaPropertyGrowth"),
			("语句", "select BinData from `MechaPropertyGrowth` where Lv=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_property.db", "select BinData from `MechaPropertyGrowth` where Lv=?");
	}

	public static IReadOnlyList<MechaPropertyGrowth>? GetConfigList(int p0Lv, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaPropertyGrowth> readOnlyList = (IReadOnlyList<MechaPropertyGrowth>)ConfigCommon.GetConfig($"{"MechaPropertyGrowthByLv"}#{p0Lv}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Lv", (object)p0Lv));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Lv, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MechaPropertyGrowth> list = new List<MechaPropertyGrowth>();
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
			MechaPropertyGrowth rootAsMechaPropertyGrowth = MechaPropertyGrowth.GetRootAsMechaPropertyGrowth(new ByteBuffer(array));
			list.Add(rootAsMechaPropertyGrowth);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"MechaPropertyGrowthByLv"}#{p0Lv}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
