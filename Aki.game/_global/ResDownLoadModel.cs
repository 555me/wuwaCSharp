using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update;

[Model(0)]
public class ResDownLoadModel : ModelBase
{
	public int CurrentDownLoadVideo = -1;

	private Nullable ResSizeType;

	private static ResDownLoadModel? _Instance;

	public static ResDownLoadModel Instance => _Instance;

	protected override bool OnInit()
	{
		VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)5).SetDownLoadStateChangeCallBack((Action<EVideoDownloadStatus>)OnDownLoadStateChange);
		VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)5).SetDownLoadFailedCallBack((Action<bool>)OnDownLoadFailed);
		return true;
	}

	protected override bool OnClear()
	{
		ResSizeType = null;
		return true;
	}

	public void OnDownLoadStateChange(EVideoDownloadStatus state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Invalid comparison between Unknown and I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 3)
		{
			if (UiManager.Instance.IsViewOpen(EUiViewName.ResDownLoadView))
			{
				UiManager.Instance.CloseView(EUiViewName.ResDownLoadView);
			}
			EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
			if ((playerGender == EPlayerGender.Female && CurrentDownLoadVideo == 3) || (playerGender == EPlayerGender.Male && CurrentDownLoadVideo == 4))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DownloadCompletedTip1");
			}
			else if ((playerGender == EPlayerGender.Male && CurrentDownLoadVideo == 3) || (playerGender == EPlayerGender.Female && CurrentDownLoadVideo == 4))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DownloadCompletedTip2");
			}
			CurrentDownLoadVideo = -1;
		}
		else if ((int)state == 2)
		{
			CurrentDownLoadVideo = -1;
		}
		QuestResourceModel.Instance.RefreshCachePrepareResourceSize();
		EventSystem.Instance.Emit<EVideoDownloadStatus>(EEventName.ResDownLoadStateRefresh, state);
	}

	public void OnDownLoadFailed(bool noFreeSize)
	{
		if (noFreeSize)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DownLoadTips_NotEnough");
		}
	}

	public (float, EVideoDownloadStatus) DownLoadPercentage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		EVideoDownloadStatus downLoadState = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).GetDownLoadState();
		EVideoDownloadStatus downLoadState2 = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).GetDownLoadState();
		if ((int)downLoadState == 1)
		{
			ResSizeType = (EVideoResSizeType)3;
		}
		else if ((int)downLoadState2 == 1)
		{
			ResSizeType = (EVideoResSizeType)4;
		}
		else if (!ResSizeType.HasValue)
		{
			if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male)
			{
				ResSizeType = (EVideoResSizeType)4;
			}
			else
			{
				ResSizeType = (EVideoResSizeType)3;
			}
		}
		VideoUpdater videoUpdater = VideoUpdateManager.Instance.GetVideoUpdater(ResSizeType.Value);
		(long, long, long, long) downLoadProgress = videoUpdater.GetDownLoadProgress();
		if (downLoadProgress.Item3 != 0L && downLoadProgress.Item2 > 0)
		{
			return ((float)downLoadProgress.Item2 / (float)downLoadProgress.Item3, videoUpdater.GetDownLoadState());
		}
		long videoResSavedSize = VideoResUpdate.Instance.GetVideoResSavedSize(ResSizeType.Value);
		long videoResSize = VideoResUpdate.Instance.GetVideoResSize(ResSizeType.Value);
		return ((float)videoResSavedSize / (float)videoResSize, videoUpdater.GetDownLoadState());
	}

	public bool NeedShowBattleViewButton()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Invalid comparison between Unknown and I4
		QuestResourceModel.Instance.CalcPrepareResource();
		if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male && VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)4) != VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)4))
		{
			return true;
		}
		if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female && VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)3) != VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)3))
		{
			return true;
		}
		if (VideoResUpdate.Instance.GetIsResPakDownloading((EVideoResSizeType)4))
		{
			return true;
		}
		if (VideoResUpdate.Instance.GetIsResPakDownloading((EVideoResSizeType)3))
		{
			return true;
		}
		if ((int)VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)3).GetDownLoadState() == 1)
		{
			return true;
		}
		if ((int)VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)4).GetDownLoadState() == 1)
		{
			return true;
		}
		return false;
	}

	public static ResDownLoadModel GetOrCreateInstance()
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
		_Instance = new ResDownLoadModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResDownLoadModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
