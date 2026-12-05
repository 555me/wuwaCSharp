using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigAnimalStandbyMontageByBp : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_animalstandbymotnageconfig.db";

	private const string FILE = "k.可视化编辑/c.Csv/d.动物待机动作/*.csv*";

	private const string TABLE = "AnimalStandbyMontage";

	private const string COMMAND = "select BinData from `AnimalStandbyMontage` where Bp=?";

	private const string KEY_PREFIX = "AnimalStandbyMontageByBp";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigAnimalStandbyMontageByBp()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_animalstandbymotnageconfig.db"),
			("文件", "k.可视化编辑/c.Csv/d.动物待机动作/*.csv*"),
			("表名", "AnimalStandbyMontage"),
			("语句", "select BinData from `AnimalStandbyMontage` where Bp=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_animalstandbymotnageconfig.db", "select BinData from `AnimalStandbyMontage` where Bp=?");
	}

	public static IReadOnlyList<AnimalStandbyMontage>? GetConfigList(string p0Bp, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<AnimalStandbyMontage> readOnlyList = (IReadOnlyList<AnimalStandbyMontage>)ConfigCommon.GetConfig("AnimalStandbyMontageByBp#" + p0Bp);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("Bp", (object)p0Bp));
		if (!ConfigCommon.BindString(HandleId, 1, p0Bp, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<AnimalStandbyMontage> list = new List<AnimalStandbyMontage>();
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
			AnimalStandbyMontage rootAsAnimalStandbyMontage = AnimalStandbyMontage.GetRootAsAnimalStandbyMontage(new ByteBuffer(array));
			list.Add(rootAsAnimalStandbyMontage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("AnimalStandbyMontageByBp#" + p0Bp, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
