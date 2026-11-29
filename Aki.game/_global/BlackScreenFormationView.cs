using System;
using UnrealEngine;

public class BlackScreenFormationView : BlackScreenViewBase
{
	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly BlackScreenViewData ViewData = new BlackScreenViewData();

	private bool SkipOpeningTransition;

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnCloseEvent);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.ShowWithOutAnim, ShowWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Show, ShowDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.HideWithOutAnim, HideWithOutAnimDelegate);
		ViewData.RegisterStateDelegate(BlackScreenViewData.EState.Hide, HideDelegate);
		LguiUtil.Instance.SetActorIsPermanent((AActor?)(object)RootActor, isPermanent: true, hasChild: true);
		if (!SkipOpeningTransition)
		{
			ViewData.TriggerCurrentStateDelegate();
		}
		else
		{
			SkipTransition();
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		ResetPromiseData();
	}

	private void OnCloseEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "编队过渡幕开始动画结束", new ReadOnlySpan<(string, object)>(("动画名称", (object)sequenceName)));
			TryFinishShowPromise();
		}
		else if (sequenceName == "Close")
		{
			Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "编队过渡幕关闭动画结束", new ReadOnlySpan<(string, object)>(("动画名称", (object)sequenceName)));
			SetUiActive(visibility: false);
			TryFinishHidePromise();
		}
	}

	private void ShowWithOutAnimDelegate()
	{
		Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "开始显示特殊过渡幕", default(ReadOnlySpan<(string, object)>));
		if (Formation3DLoadSettings.IsOptimizationEnabled())
		{
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName("Start", blockClick: false, null, bJumpToLastFrame: true);
		}
		SetUiActive(visibility: true);
		TryFinishShowPromise();
	}

	private void ShowDelegate()
	{
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "开始显示特殊过渡幕", new ReadOnlySpan<(string, object)>(("动画名称", (object)"Start")));
		SetUiActive(visibility: true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void HideWithOutAnimDelegate()
	{
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "开始隐藏特殊过渡幕", default(ReadOnlySpan<(string, object)>));
		SetUiActive(visibility: false);
		TryFinishShowPromise();
		TryFinishHidePromise();
	}

	private void HideDelegate()
	{
		LevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		Log.Instance.Info((ELogModule)218, (ELogAuthor)108, "开始隐藏特殊过渡幕", new ReadOnlySpan<(string, object)>(("动画名称", (object)"Close")));
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}

	private void TryFinishShowPromise()
	{
		CustomPromise? showPromise = ShowPromise;
		if (showPromise != null && showPromise.IsPending)
		{
			FinishShowPromise();
		}
	}

	private void TryFinishHidePromise()
	{
		CustomPromise? hidePromise = HidePromise;
		if (hidePromise != null && hidePromise.IsPending)
		{
			FinishHidePromise();
		}
	}

	private void SkipTransition()
	{
		ViewData.SwitchState(BlackScreenViewData.EState.None);
		LevelSequencePlayer?.StopPlayingSequence();
		SetUiActive(visibility: false);
		TryFinishShowPromise();
		TryFinishHidePromise();
	}

	public override void ShowTemp(string showAnimType, string colorType)
	{
		int skipOpeningTransition;
		if (Formation3DLoadSettings.IsOptimizationEnabled())
		{
			FormationModel instance = FormationModel.Instance;
			skipOpeningTransition = ((instance == null || !instance.IsViewSwitching()) ? 1 : 0);
		}
		else
		{
			skipOpeningTransition = 0;
		}
		SkipOpeningTransition = (byte)skipOpeningTransition != 0;
		CreateShowPromise();
		if (SkipOpeningTransition)
		{
			SkipTransition();
			return;
		}
		bool flag = showAnimType != "None";
		ViewData.SwitchState((!flag) ? BlackScreenViewData.EState.ShowWithOutAnim : BlackScreenViewData.EState.Show);
	}

	public override void HideTemp(string hideAnimType)
	{
		CreateHidePromise();
		if (SkipOpeningTransition)
		{
			SkipTransition();
			return;
		}
		bool flag = hideAnimType != "None";
		ViewData.SwitchState(flag ? BlackScreenViewData.EState.Hide : BlackScreenViewData.EState.HideWithOutAnim);
	}
}
