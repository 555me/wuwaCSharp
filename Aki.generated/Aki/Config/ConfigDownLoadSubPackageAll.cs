using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigDownLoadSubPackageAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_download.db";

	private const string FILE = "b.包体管理.xlsx";

	private const string TABLE = "DownLoadSubPackage";

	private const string COMMAND = "select BinData from `DownLoadSubPackage`";

	private const string KEY_PREFIX = "DownLoadSubPackageAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigDownLoadSubPackageAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_download.db"),
			("文件", "b.包体管理.xlsx"),
			("表名", "DownLoadSubPackage"),
			("语句", "select BinData from `DownLoadSubPackage`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_download.db", "select BinData from `DownLoadSubPackage`");
	}

	public static IReadOnlyList<DownLoadSubPackage>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<DownLoadSubPackage> readOnlyList = (IReadOnlyList<DownLoadSubPackage>)ConfigCommon.GetConfig("DownLoadSubPackageAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<DownLoadSubPackage> list = new List<DownLoadSubPackage>();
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
			DownLoadSubPackage rootAsDownLoadSubPackage = DownLoadSubPackage.GetRootAsDownLoadSubPackage(new ByteBuffer(array));
			list.Add(rootAsDownLoadSubPackage);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("DownLoadSubPackageAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
