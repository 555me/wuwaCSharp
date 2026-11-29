using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDamageTextAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_damage_text.db";

	private const string FILE = "s.伤害飘字.xlsx";

	private const string TABLE = "DamageText";

	private const string COMMAND = "select BinData from `DamageText`";

	private const string KEY_PREFIX = "DamageTextAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDamageTextAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_damage_text.db"),
			("文件", "s.伤害飘字.xlsx"),
			("表名", "DamageText"),
			("语句", "select BinData from `DamageText`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_damage_text.db", "select BinData from `DamageText`");
	}

	public static IReadOnlyList<DamageText>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DamageText> readOnlyList = (IReadOnlyList<DamageText>)ConfigCommon.GetConfig("DamageTextAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DamageText> list = new List<DamageText>();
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
			DamageText rootAsDamageText = DamageText.GetRootAsDamageText(new ByteBuffer(array));
			list.Add(rootAsDamageText);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DamageTextAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
