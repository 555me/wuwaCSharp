using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhotoDetailPanelBase : UiPanelBase
{
	private int TabId;

	private int CurrentSubTabId;

	protected PhotoMainViewModel ViewModel;

	private LevelSequencePlayer? SequencePlayer;

	protected virtual int TabLockPanelIndex => -1;

	protected virtual int SubTabLockPanelIndex => -1;

	protected virtual string SubTabSwitchSequenceName => "Switch1";

	protected bool IsCurrentTabBanned => PhotographConfig.Instance.IsTabBanned(ViewModel.CurrentMode, TabId);

	protected bool IsCurrentSubTabBanned
	{
		get
		{
			if (!IsCurrentTabBanned)
			{
				return PhotographConfig.Instance.IsSubTabBanned(ViewModel.CurrentMode, CurrentSubTabId);
			}
			return false;
		}
	}

	public void SetViewModel(PhotoMainViewModel viewModel)
	{
		ViewModel = viewModel;
	}

	public void SetTabId(int tabId)
	{
		TabId = tabId;
	}

	public void ShowDetail()
	{
		SetUiActive(visibility: true);
		PlaySwitchAnim();
		RefreshLockState();
		RefreshDetail();
	}

	public void RefreshLockState()
	{
		PhotoCameraType currentMode = ViewModel.CurrentMode;
		bool flag = PhotographConfig.Instance.IsTabBanned(currentMode, TabId);
		bool isActive = !flag && PhotographConfig.Instance.IsSubTabBanned(currentMode, CurrentSubTabId);
		SetLockPanelActive(TabLockPanelIndex, flag);
		SetLockPanelActive(SubTabLockPanelIndex, isActive);
		RefreshContentVisible();
	}

	protected virtual void RefreshContentVisible()
	{
	}

	protected void SetSubTabId(int subTabId, bool playSwitchAnim = false)
	{
		CurrentSubTabId = subTabId;
		if (playSwitchAnim)
		{
			PlaySequence(SubTabSwitchSequenceName);
		}
		RefreshLockState();
	}

	private void SetLockPanelActive(int index, bool isActive)
	{
		if (index >= 0)
		{
			UUIItem? item = GetItem(index);
			if (item != null)
			{
				item.SetUIActive(isActive);
			}
		}
	}

	public virtual void RefreshDetail()
	{
	}

	public virtual void OnTick(float delta)
	{
	}

	public virtual void HideDetail()
	{
		SetUiActive(visibility: false);
	}

	public void PlaySwitchAnim()
	{
		PlaySequence("Switch");
	}

	protected void PlaySequence(string sequenceName)
	{
		if (SequencePlayer == null)
		{
			SequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		SequencePlayer.PlayLevelSequenceByName(sequenceName);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}
}
