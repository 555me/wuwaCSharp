using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigFishingTechEffectByType : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_fishing.db";

	private const string FILE = "b.捕鱼船坞.xlsx";

	private const string TABLE = "FishingTechEffect";

	private const string COMMAND = "select BinData from `FishingTechEffect` where Type=?";

	private const string KEY_PREFIX = "FishingTechEffectByType";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigFishingTechEffectByType()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_fishing.db"),
			("文件", "b.捕鱼船坞.xlsx"),
			("表名", "FishingTechEffect"),
			("语句", "select BinData from `FishingTechEffect` where Type=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_fishing.db", "select BinData from `FishingTechEffect` where Type=?");
	}

	public static IReadOnlyList<FishingTechEffect>? GetConfigList(int p0Type, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<FishingTechEffect> readOnlyList = (IReadOnlyList<FishingTechEffect>)ConfigCommon.GetConfig($"{"FishingTechEffectByType"}#{p0Type}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Type", (object)p0Type));
		if (!ConfigCommon.BindInt(HandleId, 1, p0Type, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<FishingTechEffect> list = new List<FishingTechEffect>();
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
			FishingTechEffect rootAsFishingTechEffect = FishingTechEffect.GetRootAsFishingTechEffect(new ByteBuffer(array));
			list.Add(rootAsFishingTechEffect);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"FishingTechEffectByType"}#{p0Type}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
