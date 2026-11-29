using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigHeadIconEnergyBarAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_battleheadicon.db";

	private const string FILE = "j.角色战斗界面头像.xlsx";

	private const string TABLE = "HeadIconEnergyBar";

	private const string COMMAND = "select BinData from `HeadIconEnergyBar`";

	private const string KEY_PREFIX = "HeadIconEnergyBarAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigHeadIconEnergyBarAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_battleheadicon.db"),
			("文件", "j.角色战斗界面头像.xlsx"),
			("表名", "HeadIconEnergyBar"),
			("语句", "select BinData from `HeadIconEnergyBar`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_battleheadicon.db", "select BinData from `HeadIconEnergyBar`");
	}

	public static IReadOnlyList<HeadIconEnergyBar>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<HeadIconEnergyBar> readOnlyList = (IReadOnlyList<HeadIconEnergyBar>)ConfigCommon.GetConfig("HeadIconEnergyBarAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<HeadIconEnergyBar> list = new List<HeadIconEnergyBar>();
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
			HeadIconEnergyBar rootAsHeadIconEnergyBar = HeadIconEnergyBar.GetRootAsHeadIconEnergyBar(new ByteBuffer(array));
			list.Add(rootAsHeadIconEnergyBar);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("HeadIconEnergyBarAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
