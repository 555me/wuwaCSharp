using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCompositeRewardDisplayAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_rewardui.db";

	private const string FILE = "j.奖励界面表现.xlsx";

	private const string TABLE = "CompositeRewardDisplay";

	private const string COMMAND = "select BinData from `CompositeRewardDisplay`";

	private const string KEY_PREFIX = "CompositeRewardDisplayAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCompositeRewardDisplayAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_rewardui.db"),
			("文件", "j.奖励界面表现.xlsx"),
			("表名", "CompositeRewardDisplay"),
			("语句", "select BinData from `CompositeRewardDisplay`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_rewardui.db", "select BinData from `CompositeRewardDisplay`");
	}

	public static IReadOnlyList<CompositeRewardDisplay>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CompositeRewardDisplay> readOnlyList = (IReadOnlyList<CompositeRewardDisplay>)ConfigCommon.GetConfig("CompositeRewardDisplayAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CompositeRewardDisplay> list = new List<CompositeRewardDisplay>();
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
			CompositeRewardDisplay rootAsCompositeRewardDisplay = CompositeRewardDisplay.GetRootAsCompositeRewardDisplay(new ByteBuffer(array));
			list.Add(rootAsCompositeRewardDisplay);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CompositeRewardDisplayAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
