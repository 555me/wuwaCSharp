using System;
using Aki.Config;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using Cysharp.Threading.Tasks;

public class PhotoMainViewModel
{
	private PhotoCameraType CurrentModeInternal;

	public Action<PhotoCameraType>? OnModeChanged;

	public Func<PhotoCameraType, UniTask>? OnRequestPlaySwitchModeAnim;

	public Func<PhotoCameraType, UniTask>? OnRequestWaitSwitchModeAnimEnd;

	private bool IsSwitchingModeInternal;

	public Action<bool>? OnSwitchingModeChanged;

	private int CurrentTabIdInternal;

	public Action<int>? OnTabChanged;

	private int LastTabIdInternal;

	public float FovInputValue;

	public float MoveForwardInputValue;

	public float MoveRightInputValue;

	public float MoveUpInputValue;

	public Action? OnRequestClose;

	public Action? OnRequestHideUi;

	public Action<bool>? OnFilterDetailModeChanged;

	public Action? OnDetailPanelClosed;

	public Action? OnDetailPanelOpened;

	public Action<PhotoSticker>? OnRequestCreateSticker;

	public Action? OnRequestRemoveSticker;

	public Action? OnCameraReset;

	private int CurrentStickerIdInternal = 1;

	public Action<bool>? OnStickerSelectedChanged;

	public Action? OnStickerRemoved;

	public const int DEFAULT_FRAME_ID = 1;

	private int CurrentFrameIdInternal = 1;

	public Action<int>? OnFrameSelected;

	public const int DEFAULT_SELECT_ID = 1;

	public int CurrentWeatherId;

	public int CurrentWindId = 1;

	public int CurrentWindStrength;

	public int CurrentAtmosphereId = 1;

	public int CurrentAtmosphereStrength;

	public int CurrentLightId = 1;

	public int CurrentLightDirection;

	public int CurrentExpressionId = 1;

	public int CurrentSelfieMotionId = 1;

	public int CurrentTemplateId = 1;

	public PhotoCameraType CurrentMode => CurrentModeInternal;

	public bool IsSwitchingMode => IsSwitchingModeInternal;

	public int CurrentTabId => CurrentTabIdInternal;

	public int LastTabId => LastTabIdInternal;

	public int CurrentStickerId => CurrentStickerIdInternal;

	public int CurrentFrameId => CurrentFrameIdInternal;

	public UniTask PlaySwitchModeAnimAsync(PhotoCameraType target)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return OnRequestPlaySwitchModeAnim?.Invoke(target) ?? UniTask.CompletedTask;
	}

	public UniTask WaitSwitchModeAnimEndAsync(PhotoCameraType target)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return OnRequestWaitSwitchModeAnimEnd?.Invoke(target) ?? UniTask.CompletedTask;
	}

	public void SetMode(PhotoCameraType mode)
	{
		if (CurrentModeInternal != mode)
		{
			CurrentModeInternal = mode;
			OnModeChanged?.Invoke(mode);
		}
	}

	public void SetSwitchingMode(bool switching)
	{
		if (IsSwitchingModeInternal != switching)
		{
			IsSwitchingModeInternal = switching;
			OnSwitchingModeChanged?.Invoke(switching);
		}
	}

	public void SetTabId(int tabId)
	{
		if (CurrentTabIdInternal != tabId)
		{
			CurrentTabIdInternal = tabId;
			OnTabChanged?.Invoke(tabId);
		}
	}

	public void SetLastTabId(int tabId)
	{
		LastTabIdInternal = tabId;
	}

	public void SetStickerId(int stickerId)
	{
		CurrentStickerIdInternal = stickerId;
	}

	public void SetFrameId(int frameId)
	{
		if (CurrentFrameIdInternal != frameId)
		{
			CurrentFrameIdInternal = frameId;
			OnFrameSelected?.Invoke(frameId);
		}
	}

	public void ResetFrameId()
	{
		CurrentFrameIdInternal = 1;
	}
}
