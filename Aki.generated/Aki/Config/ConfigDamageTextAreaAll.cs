using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDamageTextAreaAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_damage_text.db";

	private const string FILE = "s.伤害飘字.xlsx";

	private const string TABLE = "DamageTextArea";

	private const string COMMAND = "select BinData from `DamageTextArea`";

	private const string KEY_PREFIX = "DamageTextAreaAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDamageTextAreaAll()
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
			("表名", "DamageTextArea"),
			("语句", "select BinData from `DamageTextArea`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_damage_text.db", "select BinData from `DamageTextArea`");
	}

	public static IReadOnlyList<DamageTextArea>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DamageTextArea> readOnlyList = (IReadOnlyList<DamageTextArea>)ConfigCommon.GetConfig("DamageTextAreaAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DamageTextArea> list = new List<DamageTextArea>();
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
			DamageTextArea rootAsDamageTextArea = DamageTextArea.GetRootAsDamageTextArea(new ByteBuffer(array));
			list.Add(rootAsDamageTextArea);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DamageTextAreaAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
