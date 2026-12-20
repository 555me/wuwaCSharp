using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigPhonographMusicByAlbumId : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_phonograph.db";

	private const string FILE = "l.留声机.xlsx";

	private const string TABLE = "PhonographMusic";

	private const string COMMAND = "select BinData from `PhonographMusic` where AlbumId=? ORDER BY Id";

	private const string KEY_PREFIX = "PhonographMusicByAlbumId";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigPhonographMusicByAlbumId()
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
			("表名", "PhonographMusic"),
			("语句", "select BinData from `PhonographMusic` where AlbumId=? ORDER BY Id")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_phonograph.db", "select BinData from `PhonographMusic` where AlbumId=? ORDER BY Id");
	}

	public static IReadOnlyList<PhonographMusic>? GetConfigList(int p0AlbumId, bool useCache = true)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<PhonographMusic> readOnlyList = (IReadOnlyList<PhonographMusic>)ConfigCommon.GetConfig($"{"PhonographMusicByAlbumId"}#{p0AlbumId}");
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("AlbumId", (object)p0AlbumId));
		if (!ConfigCommon.BindInt(HandleId, 1, p0AlbumId, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<PhonographMusic> list = new List<PhonographMusic>();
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
			PhonographMusic rootAsPhonographMusic = PhonographMusic.GetRootAsPhonographMusic(new ByteBuffer(array));
			list.Add(rootAsPhonographMusic);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig($"{"PhonographMusicByAlbumId"}#{p0AlbumId}", (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
