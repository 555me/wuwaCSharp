using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhonographAlbumAll : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonograph.db";

	private const string FILE = "l.留声机.xlsx";

	private const string TABLE = "PhonographAlbum";

	private const string COMMAND = "select BinData from `PhonographAlbum`";

	private const string KEY_PREFIX = "PhonographAlbumAll";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhonographAlbumAll()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_phonograph.db"),
			("文件", "l.留声机.xlsx"),
			("表名", "PhonographAlbum"),
			("语句", "select BinData from `PhonographAlbum`")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonograph.db", "select BinData from `PhonographAlbum`");
	}

	public static IReadOnlyList<PhonographAlbum>? GetConfigList(bool useCache = true)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhonographAlbum> readOnlyList = (IReadOnlyList<PhonographAlbum>)ConfigCommon.GetConfig("PhonographAlbumAll");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		List<PhonographAlbum> list = new List<PhonographAlbum>();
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
			PhonographAlbum rootAsPhonographAlbum = PhonographAlbum.GetRootAsPhonographAlbum(new ByteBuffer(array));
			list.Add(rootAsPhonographAlbum);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("PhonographAlbumAll", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
