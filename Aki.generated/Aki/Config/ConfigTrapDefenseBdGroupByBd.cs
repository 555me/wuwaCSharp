using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigTrapDefenseBdGroupByBd : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_trapdefense.db";

	private const string FILE = "x.陷阱塔防活动_增益.xlsx";

	private const string TABLE = "TrapDefenseBdGroup";

	private const string COMMAND = "select BinData from `TrapDefenseBdGroup` where BelongBd=?";

	private const string KEY_PREFIX = "TrapDefenseBdGroupByBd";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigTrapDefenseBdGroupByBd()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_trapdefense.db"),
			("文件", "x.陷阱塔防活动_增益.xlsx"),
			("表名", "TrapDefenseBdGroup"),
			("语句", "select BinData from `TrapDefenseBdGroup` where BelongBd=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_trapdefense.db", "select BinData from `TrapDefenseBdGroup` where BelongBd=?");
	}

	public static IReadOnlyList<TrapDefenseBdGroup>? GetConfigList(int p0BelongBd, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<TrapDefenseBdGroup> readOnlyList = (IReadOnlyList<TrapDefenseBdGroup>)ConfigCommon.GetConfig($"{"TrapDefenseBdGroupByBd"}#{p0BelongBd}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("BelongBd", (object)p0BelongBd));
		if (!ConfigCommon.BindInt(HandleId, 1, p0BelongBd, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<TrapDefenseBdGroup> list = new List<TrapDefenseBdGroup>();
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
			TrapDefenseBdGroup rootAsTrapDefenseBdGroup = TrapDefenseBdGroup.GetRootAsTrapDefenseBdGroup(new ByteBuffer(array));
			list.Add(rootAsTrapDefenseBdGroup);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"TrapDefenseBdGroupByBd"}#{p0BelongBd}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
