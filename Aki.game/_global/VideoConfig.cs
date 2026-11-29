using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Plot;

[Config(0)]
public class VideoConfig : ConfigBase
{
	private static VideoConfig? _Instance;

	public static VideoConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public Nullable GetVideoData(string videoName)
	{
		EPlayerGender ePlayerGender = PlayerInfoModel.Instance.GetPlayerGender();
		if (ePlayerGender == EPlayerGender.None)
		{
			ePlayerGender = EPlayerGender.Female;
		}
		Nullable config = ConfigVideoDataByCgNameAndGirlOrBoy.GetConfig(videoName, (int)ePlayerGender, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)136, (ELogAuthor)39, "找不到cg视频配置！", new ReadOnlySpan<(string, object)>(("名称", (object)videoName)));
		}
		return config;
	}

	public IReadOnlyList<VideoSubtitle> GetVideoCaptions(string videoName, string language)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<VideoCaption> configList = ConfigVideoCaptionByCgName.GetConfigList(videoName, true);
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Warn((ELogModule)136, (ELogAuthor)39, "找不到cg字幕配置！", new ReadOnlySpan<(string, object)>(("名称", (object)videoName)));
			return new List<VideoSubtitle>();
		}
		List<VideoSubtitle> list = new List<VideoSubtitle>();
		switch (language)
		{
		case "en":
			foreach (VideoCaption item in configList)
			{
				VideoCaption current3 = item;
				if (current3.DurationEn != 0)
				{
					list.Add(new VideoSubtitle(current3.ShowMomentEn, current3.DurationEn, current3.CaptionText, current3.CaptionId, current3.IsPlaySubtitleVoice));
				}
			}
			break;
		case "ja":
			foreach (VideoCaption item2 in configList)
			{
				VideoCaption current2 = item2;
				if (current2.DurationJa != 0)
				{
					list.Add(new VideoSubtitle(current2.ShowMomentJa, current2.DurationJa, current2.CaptionText, current2.CaptionId, current2.IsPlaySubtitleVoice));
				}
			}
			break;
		case "ko":
			foreach (VideoCaption item3 in configList)
			{
				VideoCaption current = item3;
				if (current.DurationKo != 0)
				{
					list.Add(new VideoSubtitle(current.ShowMomentKo, current.DurationKo, current.CaptionText, current.CaptionId, current.IsPlaySubtitleVoice));
				}
			}
			break;
		}
		if (list.Count > 0)
		{
			return list;
		}
		foreach (VideoCaption item4 in configList)
		{
			VideoCaption current4 = item4;
			list.Add(new VideoSubtitle(current4.ShowMoment, current4.Duration, current4.CaptionText, current4.CaptionId, current4.IsPlaySubtitleVoice));
		}
		return list;
	}

	public IReadOnlyList<VideoQteConfig> GetVideoQte(string videoName, string language)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<VideoQte> configList = ConfigVideoQteByCgName.GetConfigList(videoName, true);
		if (configList == null || configList.Count == 0)
		{
			return new List<VideoQteConfig>();
		}
		List<VideoQteConfig> list = new List<VideoQteConfig>();
		switch (language)
		{
		case "en":
			foreach (VideoQte item in configList)
			{
				VideoQte current3 = item;
				if (current3.ShowMomentEn != 0)
				{
					list.Add(new VideoQteConfig(current3.ShowMomentEn, current3.QteId));
				}
			}
			break;
		case "ja":
			foreach (VideoQte item2 in configList)
			{
				VideoQte current2 = item2;
				if (current2.ShowMomentJa != 0)
				{
					list.Add(new VideoQteConfig(current2.ShowMomentJa, current2.QteId));
				}
			}
			break;
		case "ko":
			foreach (VideoQte item3 in configList)
			{
				VideoQte current = item3;
				if (current.ShowMomentKo != 0)
				{
					list.Add(new VideoQteConfig(current.ShowMomentKo, current.QteId));
				}
			}
			break;
		}
		if (list.Count > 0)
		{
			return list;
		}
		foreach (VideoQte item4 in configList)
		{
			VideoQte current4 = item4;
			list.Add(new VideoQteConfig(current4.ShowMoment, current4.QteId));
		}
		return list;
	}

	public string GetVideoCaptionText(VideoSubtitle videoCaption)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(videoCaption.CaptionText, (string)null);
		return PlotModel.Instance.PlotTextReplacer.Replace(localTextNew) ?? string.Empty;
	}

	public IReadOnlyList<VideoSound> GetVideoSounds(string videoName)
	{
		IReadOnlyList<VideoSound> configList = ConfigVideoSoundByCgNameAndGirlOrBoy.GetConfigList(videoName, 2, true);
		if (configList == null || configList.Count == 0)
		{
			EPlayerGender ePlayerGender = PlayerInfoModel.Instance.GetPlayerGender();
			if (ePlayerGender == EPlayerGender.None)
			{
				ePlayerGender = EPlayerGender.Female;
			}
			configList = ConfigVideoSoundByCgNameAndGirlOrBoy.GetConfigList(videoName, (int)ePlayerGender, true);
		}
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Warn((ELogModule)136, (ELogAuthor)39, "找不到cg字幕配置！", new ReadOnlySpan<(string, object)>(("名称", (object)videoName)));
			return new List<VideoSound>();
		}
		return configList;
	}

	public static VideoConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new VideoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VideoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
