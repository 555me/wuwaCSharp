using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAbyssRouteByRouterAndFloor : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_dangoabyss.db";

	private const string FILE = "s.深渊爬塔副本.xlsx";

	private const string TABLE = "AbyssRoute";

	private const string COMMAND = "select BinData from `AbyssRoute` where RouteId=? And Floor=?";

	private const string KEY_PREFIX = "AbyssRouteByRouterAndFloor";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAbyssRouteByRouterAndFloor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_dangoabyss.db"),
			("文件", "s.深渊爬塔副本.xlsx"),
			("表名", "AbyssRoute"),
			("语句", "select BinData from `AbyssRoute` where RouteId=? And Floor=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_dangoabyss.db", "select BinData from `AbyssRoute` where RouteId=? And Floor=?");
	}

	public static IReadOnlyList<AbyssRoute>? GetConfigList(int p0RouteId, int p1Floor, bool useCache = true)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AbyssRoute> readOnlyList = (IReadOnlyList<AbyssRoute>)ConfigCommon.GetConfig($"{"AbyssRouteByRouterAndFloor"}#{p0RouteId}#{p1Floor}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("RouteId", (object)p0RouteId));
		((List<(string, object)>)(object)LogPair).Add(("Floor", (object)p1Floor));
		if (!ConfigCommon.BindInt(HandleId, 1, p0RouteId, (LogList<(string, object)>)(object)LogPair) || !ConfigCommon.BindInt(HandleId, 2, p1Floor, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AbyssRoute> list = new List<AbyssRoute>();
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
			AbyssRoute rootAsAbyssRoute = AbyssRoute.GetRootAsAbyssRoute(new ByteBuffer(array));
			list.Add(rootAsAbyssRoute);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"AbyssRouteByRouterAndFloor"}#{p0RouteId}#{p1Floor}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
