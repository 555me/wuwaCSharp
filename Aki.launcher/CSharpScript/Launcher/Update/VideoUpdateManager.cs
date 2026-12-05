using System.Collections.Generic;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;

namespace CSharpScript.Launcher.Update;

public class VideoUpdateManager : Singleton
{
	private VideoUpdater? LoginLoadingUpdater;

	private VideoUpdater? InGameUpdater;

	private readonly Dictionary<string, VideoUpdater> VideoUpdaterMapWithName = new Dictionary<string, VideoUpdater>();

	private readonly Dictionary<EVideoResSizeType, VideoUpdater> VideoUpdaterMap = new Dictionary<EVideoResSizeType, VideoUpdater>();

	private static VideoUpdateManager? _instance;

	public static VideoUpdateManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new VideoUpdateManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private VideoUpdater CreateUpdater(string name)
	{
		VideoUpdater videoUpdater = new VideoUpdater();
		videoUpdater.Downloader = new UrlPrefixDownload();
		VideoUpdateUiEvent videoUpdateUiEvent = null;
		UpdateReportEvent reportEvent = new UpdateReportEvent(name);
		videoUpdateUiEvent = new VideoUpdateUiEvent();
		videoUpdater.DiffUpdater = new DiffUpdate(new List<ResPackageInfo>(), videoUpdater.Downloader, videoUpdateUiEvent, reportEvent, forceUpdate: true, EUpdateType.IndependentLang);
		videoUpdater.Init(videoUpdateUiEvent);
		return videoUpdater;
	}

	public VideoUpdater GetInGameUpdater()
	{
		if (InGameUpdater == null)
		{
			InGameUpdater = CreateUpdater("in-game");
		}
		return InGameUpdater;
	}

	public VideoUpdater GetVideoUpdater(EVideoResSizeType resType)
	{
		if (VideoUpdaterMap.ContainsKey(resType))
		{
			return VideoUpdaterMap[resType];
		}
		VideoUpdater videoUpdater = CreateUpdater($"{resType}");
		VideoUpdaterMap[resType] = videoUpdater;
		return videoUpdater;
	}

	public VideoUpdater GetVideoUpdaterWithName(EVideoResSizeType resType, string name)
	{
		string text = $"{resType}_{name}";
		if (VideoUpdaterMapWithName.ContainsKey(text))
		{
			return VideoUpdaterMapWithName[text];
		}
		VideoUpdater videoUpdater = CreateUpdater(text);
		VideoUpdaterMapWithName[text] = videoUpdater;
		return videoUpdater;
	}

	public VideoUpdater GetLoginLoadingUpdater()
	{
		if (LoginLoadingUpdater == null)
		{
			LoginLoadingUpdater = CreateUpdater("login-loading");
		}
		return LoginLoadingUpdater;
	}

	public void StopAllDownload()
	{
		if (InGameUpdater != null)
		{
			InGameUpdater.Pause();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		VideoUpdateManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static VideoUpdateManager()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
