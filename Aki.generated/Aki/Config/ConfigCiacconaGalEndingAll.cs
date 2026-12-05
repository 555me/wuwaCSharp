using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigCiacconaGalEndingAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_ciacconagal.db";

	private const string FILE = "x.夏空活动.xlsx";

	private const string TABLE = "CiacconaGalEnding";

	private const string COMMAND = "select BinData from `CiacconaGalEnding`";

	private const string KEY_PREFIX = "CiacconaGalEndingAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigCiacconaGalEndingAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_ciacconagal.db"),
			("文件", "x.夏空活动.xlsx"),
			("表名", "CiacconaGalEnding"),
			("语句", "select BinData from `CiacconaGalEnding`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_ciacconagal.db", "select BinData from `CiacconaGalEnding`");
	}

	public static IReadOnlyList<CiacconaGalEnding>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<CiacconaGalEnding> readOnlyList = (IReadOnlyList<CiacconaGalEnding>)ConfigCommon.GetConfig("CiacconaGalEndingAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<CiacconaGalEnding> list = new List<CiacconaGalEnding>();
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
			CiacconaGalEnding rootAsCiacconaGalEnding = CiacconaGalEnding.GetRootAsCiacconaGalEnding(new ByteBuffer(array));
			list.Add(rootAsCiacconaGalEnding);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("CiacconaGalEndingAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
