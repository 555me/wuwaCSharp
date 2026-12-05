using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Google.FlatBuffers;

namespace Aki.Config;

public class ConfigMusicSubTitleBySubtitleGroupTag : IConfigQuery, IStaticVariableResetter
{
	private const string DB = "db_musicsubtitle.db";

	private const string FILE = "k.可视化编辑/c.Csv/y.音乐字幕/*.csv*";

	private const string TABLE = "MusicSubTitle";

	private const string COMMAND = "select BinData from `MusicSubTitle` where SubtitleGroupTag=?";

	private const string KEY_PREFIX = "MusicSubTitleBySubtitleGroupTag";

	private static ConfigLogList<(string, object?)>? LogPair;

	private static int HandleId;

	static ConfigMusicSubTitleBySubtitleGroupTag()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		LogPair = new ConfigLogList<(string, object)>();
		LogPair.SetHeaders(new (string, object)[4]
		{
			("数据库", "db_musicsubtitle.db"),
			("文件", "k.可视化编辑/c.Csv/y.音乐字幕/*.csv*"),
			("表名", "MusicSubTitle"),
			("语句", "select BinData from `MusicSubTitle` where SubtitleGroupTag=?")
		});
	}

	public static void ResetStaticDefaultValue()
	{
		LogPair = null;
		HandleId = 0;
	}

	public static void Init()
	{
		HandleId = ConfigCommon.InitDataStatement(HandleId, "db_musicsubtitle.db", "select BinData from `MusicSubTitle` where SubtitleGroupTag=?");
	}

	public static IReadOnlyList<MusicSubTitle>? GetConfigList(string p0SubtitleGroupTag, bool useCache = true)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		if (!ConfigCommon.CheckStatement(HandleId, (LogList<(string, object)>)(object)LogPair))
		{
			return null;
		}
		if (useCache)
		{
			IReadOnlyList<MusicSubTitle> readOnlyList = (IReadOnlyList<MusicSubTitle>)ConfigCommon.GetConfig("MusicSubTitleBySubtitleGroupTag#" + p0SubtitleGroupTag);
			if (readOnlyList != null)
			{
				return readOnlyList;
			}
		}
		((List<(string, object)>)(object)LogPair).Clear();
		((List<(string, object)>)(object)LogPair).Add(("SubtitleGroupTag", (object)p0SubtitleGroupTag));
		if (!ConfigCommon.BindString(HandleId, 1, p0SubtitleGroupTag, (LogList<(string, object)>)(object)LogPair))
		{
			ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
			return null;
		}
		List<MusicSubTitle> list = new List<MusicSubTitle>();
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
			MusicSubTitle rootAsMusicSubTitle = MusicSubTitle.GetRootAsMusicSubTitle(new ByteBuffer(array));
			list.Add(rootAsMusicSubTitle);
		}
		if (useCache)
		{
			ConfigCommon.SaveConfig("MusicSubTitleBySubtitleGroupTag#" + p0SubtitleGroupTag, (object)list, list.Count);
		}
		ConfigCommon.Reset(HandleId, (LogList<(string, object)>)(object)LogPair);
		return list;
	}
}
