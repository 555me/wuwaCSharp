using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMechaDyeColorAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_mecha.db";

	private const string FILE = "j.机甲.xlsx";

	private const string TABLE = "MechaDyeColor";

	private const string COMMAND = "select BinData from `MechaDyeColor`";

	private const string KEY_PREFIX = "MechaDyeColorAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMechaDyeColorAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_mecha.db"),
			("文件", "j.机甲.xlsx"),
			("表名", "MechaDyeColor"),
			("语句", "select BinData from `MechaDyeColor`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_mecha.db", "select BinData from `MechaDyeColor`");
	}

	public static IReadOnlyList<MechaDyeColor>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MechaDyeColor> readOnlyList = (IReadOnlyList<MechaDyeColor>)ConfigCommon.GetConfig("MechaDyeColorAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<MechaDyeColor> list = new List<MechaDyeColor>();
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
			MechaDyeColor rootAsMechaDyeColor = MechaDyeColor.GetRootAsMechaDyeColor(new ByteBuffer(array));
			list.Add(rootAsMechaDyeColor);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MechaDyeColorAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
