using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

public abstract class LoadingViewBase : UiTickViewBase
{
	private double TipTimeElapsed;

	private double LoadingTimeElapsed;

	protected LoadingShowData? ShowData;

	private bool Closing;

	private BackToGameLoadingViewData? BackToGameLoadingViewData;

	protected LoadingViewBase(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeCreate()
	{
		LoadingModel.Instance.SetIsLoadingView(isLoadingView: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.LevelSequencePlayerBandStateChange, HandleLevelSequencePlayerBandStateChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.LevelSequencePlayerBandStateChange, (Delegate)new Action<bool>(HandleLevelSequencePlayerBandStateChange));
	}

	public string? GetGenderImage(int id)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender? ePlayerGender = PlayerInfoModel.Instance?.GetPlayerGender();
		Nullable broadcastImageConfig = LoadingConfig.Instance.GetBroadcastImageConfig(id);
		if (!broadcastImageConfig.HasValue)
		{
			return null;
		}
		BroadcastImage value;
		if (ePlayerGender != EPlayerGender.Female)
		{
			value = broadcastImageConfig.Value;
			return value.ImageM;
		}
		value = broadcastImageConfig.Value;
		return value.ImageF;
	}

	private void InitShowData()
	{
		ShowData = new LoadingShowData();
		ShowData.Initialize();
		string text = GetGenderImage(ShowData.GetImageId());
		if (BaseConfigController.Instance.GetIosAuditFirstDownloadTip())
		{
			text = "/Game/Aki/UI/UIResources/Common/Image/BgCg/T_Bgloadin10_UI.T_Bgloadin10_UI";
		}
		if (!string.IsNullOrEmpty(LoadingModel.Instance.LoadingTexturePathOverride))
		{
			text = LoadingModel.Instance.LoadingTexturePathOverride;
		}
		if (text != null)
		{
			LoadingModel.Instance.SetLoadingTexturePath(text);
			UpdateBgUi(text);
		}
	}

	protected virtual void UpdateBgUi(string path)
	{
	}

	protected override void OnStart()
	{
		HotFixSceneManager.StopHotPatchBgm();
		InitShowData();
		InitProgress();
		ChangeShowTips();
		if (LoginModel.Instance.HasBackToGameData())
		{
			BackToGameData backToGameData = LoginModel.Instance.GetBackToGameData();
			BackToGameLoadingViewData = new BackToGameLoadingViewData();
			BackToGameLoadingViewData.LoadingWidget = backToGameData.LoadingWidget;
			BackToGameLoadingViewData.RebootFinished();
			LoginModel.Instance.RemoveBackToGameData();
		}
	}

	protected void ChangeShowTips()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		TipTimeElapsed = 0.0;
		Nullable nextTip = ShowData.GetNextTip();
		if (nextTip.HasValue)
		{
			LoadingModel instance = LoadingModel.Instance;
			LoadingTipsText value = nextTip.Value;
			instance.SetLoadingTitle(value.Title);
			LoadingModel instance2 = LoadingModel.Instance;
			value = nextTip.Value;
			instance2.SetLoadingTips(value.TipsText);
			value = nextTip.Value;
			string title = value.Title;
			value = nextTip.Value;
			UpdateShowTipsUi(title, value.TipsText);
		}
	}

	protected virtual void UpdateShowTipsUi(string title, string tips)
	{
	}

	protected override void OnAfterShow()
	{
		if (BackToGameLoadingViewData != null)
		{
			GetRootItem().SetUIActive(false);
		}
		EventSystem.Instance.Emit(EEventName.LoadingViewOnAfterShow);
	}

	protected override void OnTick(float delta)
	{
		float num = delta / (float)TimeUtil.Instance.InverseMillisecond;
		LoadingTimeElapsed += num;
		TickProgress(num);
		TipTimeElapsed += num;
		if (TipTimeElapsed >= (double)LoadingModel.Instance.TipTime)
		{
			ChangeShowTips();
		}
	}

	private void TickProgress(float delta)
	{
		if (Closing)
		{
			return;
		}
		LoadingModel instance = LoadingModel.Instance;
		int num = 100;
		float num2 = Math.Min(instance.CurrentProgress + (float)(instance.Speed * instance.SpeedRate) * delta, instance.NextProgress);
		float progressRate = num2 / (float)num;
		instance.CurrentProgress = num2;
		UpdateProgress(progressRate, num2);
		while (instance.ReachHandleQueue.Size > 0)
		{
			(int, Action) front = instance.ReachHandleQueue.Front;
			if ((float)front.Item1 > num2)
			{
				break;
			}
			instance.ReachHandleQueue.Pop();
			front.Item2();
			Log.Instance.Info((ELogModule)127, (ELogAuthor)16, "TickProgress", new ReadOnlySpan<(string, object)>(("progress", (object)num2)));
		}
		int duringTime = ShowData.GetDuringTime();
		if (!Closing && num2 >= (float)num && LoadingTimeElapsed >= (double)duringTime && CanCloseOnFinish())
		{
			Closing = true;
			UiManager.Instance.CloseView(ViewInfo.Name);
			BackToGameLoadingViewData?.Close();
			BackToGameLoadingViewData = null;
		}
	}

	protected virtual bool CanCloseOnFinish()
	{
		return true;
	}

	private void InitProgress()
	{
		float currentProgress = LoadingModel.Instance.CurrentProgress;
		float progressRate = currentProgress / 100f;
		UpdateProgress(progressRate, currentProgress);
	}

	private void UpdateProgress(float progressRate, float progressValue)
	{
		BackToGameLoadingViewData?.SetProgress(progressRate);
		UpdateProgressRate(progressRate);
		UpdateProgressValue(progressValue);
	}

	private void HandleLevelSequencePlayerBandStateChange(bool state)
	{
		OnLevelSequencePlayerBandStateChange(state);
	}

	protected virtual void OnLevelSequencePlayerBandStateChange(bool state)
	{
	}

	protected abstract void UpdateProgressRate(float rate);

	protected abstract void UpdateProgressValue(float value);

	protected override void OnBeforeDestroyImplement()
	{
		LoadingModel instance = LoadingModel.Instance;
		instance.SetIsLoadingView(isLoadingView: false);
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
		while (instance.ReachHandleQueue.Size > 0)
		{
			instance.ReachHandleQueue.Pop().Item2();
			Log.Instance.Info((ELogModule)127, (ELogAuthor)16, "OnBeforeDestroyImplement", new ReadOnlySpan<(string, object)>(("loadingModel.ReachHandleQueue.Size", (object)instance.ReachHandleQueue.Size)));
		}
	}

	protected override void OnAfterDestroy()
	{
		BackToGameLoadingViewData?.Close();
	}

	protected virtual void SetTextProgressValue(int textKey, float value, string suffix = "")
	{
		double value2 = Math.Round(value);
		UUIText text = GetText(textKey);
		if (text != null && ((UnrealObject)text).IsValid())
		{
			text.SetText($"{value2}{suffix}", true);
		}
	}

	protected void SetTextureProgressRate(int textureKey, float rate)
	{
		UUITexture texture = GetTexture(textureKey);
		if (texture != null && ((UnrealObject)texture).IsValid())
		{
			texture.SetFillAmount(rate);
		}
	}
}
