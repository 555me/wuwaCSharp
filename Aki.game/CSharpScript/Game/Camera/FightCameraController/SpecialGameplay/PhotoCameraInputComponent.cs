using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Input)]
public class PhotoCameraInputComponent : PhotoCameraComponentBase
{
	private readonly IPhotoInputSnapshot RawSnapshot = new PhotoInputSnapshot
	{
		MoveForward = 0f,
		MoveRight = 0f,
		MoveUp = 0f,
		Pitch = 0f,
		Yaw = 0f,
		Roll = 0f,
		Fov = 0f
	};

	private readonly IPhotoInputSnapshot Snapshot = new PhotoInputSnapshot
	{
		MoveForward = 0f,
		MoveRight = 0f,
		MoveUp = 0f,
		Pitch = 0f,
		Yaw = 0f,
		Roll = 0f,
		Fov = 0f
	};

	private readonly Dictionary<PhotoCameraType, PhotoInputProcessorBase> Processors = new Dictionary<PhotoCameraType, PhotoInputProcessorBase>();

	private PhotoInputProcessorBase? CurrentProcessor;

	private IPhotoInputContext? Context;

	protected override void OnActivate()
	{
		Context = new PhotoInputContext
		{
			Character = Host.Character,
			Logic = Host.GetComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic)
		};
		MaskWorldInput();
		BindAxes();
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		if (currentJoystickOwner != null)
		{
			currentJoystickOwner.OnOwnerChanged = (Action<EPhotoJoystickOwner, EPhotoJoystickOwner>)Delegate.Combine(currentJoystickOwner.OnOwnerChanged, new Action<EPhotoJoystickOwner, EPhotoJoystickOwner>(OnJoystickOwnerChanged));
		}
	}

	protected override void OnDeactivate()
	{
		PhotoJoystickOwnerController currentJoystickOwner = PhotographController.Instance.CurrentJoystickOwner;
		if (currentJoystickOwner != null)
		{
			currentJoystickOwner.OnOwnerChanged = (Action<EPhotoJoystickOwner, EPhotoJoystickOwner>)Delegate.Remove(currentJoystickOwner.OnOwnerChanged, new Action<EPhotoJoystickOwner, EPhotoJoystickOwner>(OnJoystickOwnerChanged));
		}
		UnbindAxes();
		ClearCharacterMoveAxis();
		UnmaskWorldInput();
		if (CurrentProcessor != null && Context != null)
		{
			CurrentProcessor.OnExit(Context);
		}
		CurrentProcessor = null;
		Context = null;
		ResetSnapshot();
	}

	protected override void OnCharacterChanged(TsBaseCharacter? character)
	{
		if (Context is PhotoInputContext photoInputContext)
		{
			photoInputContext.Character = character;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (CurrentProcessor != null && Context != null)
		{
			CurrentProcessor.Process(RawSnapshot, Context, Snapshot);
		}
		RawSnapshot.MoveForward = 0f;
		RawSnapshot.MoveRight = 0f;
		RawSnapshot.MoveUp = 0f;
		RawSnapshot.Pitch = 0f;
		RawSnapshot.Yaw = 0f;
		RawSnapshot.Roll = 0f;
		RawSnapshot.Fov = 0f;
	}

	public IPhotoInputSnapshot GetSnapshot()
	{
		return Snapshot;
	}

	protected override void OnDestroy()
	{
		Processors.Clear();
		CurrentProcessor = null;
		Context = null;
	}

	protected override void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		if (Context != null)
		{
			if (CurrentProcessor != null)
			{
				CurrentProcessor.OnExit(Context);
			}
			CurrentProcessor = GetOrCreateProcessor(next);
			CurrentProcessor.OnEnter(Context);
			ApplyMoveControlByMode(next);
		}
	}

	private void ApplyMoveControlByMode(PhotoCameraType? mode)
	{
		bool flag = PhotoCameraUtil.IsModeAllowCharacterMove(mode) && !PhotoCameraUtil.IsMoveBlocked();
		InputController.Instance.SetMoveControlEnabled(flag, flag, flag, flag);
	}

	private PhotoInputProcessorBase GetOrCreateProcessor(PhotoCameraType mode)
	{
		if (!Processors.TryGetValue(mode, out PhotoInputProcessorBase value))
		{
			value = (PhotoInputProcessorDefine.PhotoInputProcessorMap.TryGetValue(mode, out Func<PhotoInputProcessorBase> value2) ? value2 : ((Func<PhotoInputProcessorBase>)(() => new PhotoInputProcessorBase())))();
			Processors.Add(mode, value);
		}
		return value;
	}

	private void MaskWorldInput()
	{
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.Joystick, bVisible: false);
	}

	private void UnmaskWorldInput()
	{
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
		BattleUiModel.Instance.ChildViewData?.SetChildVisible(EBattleUiVisibleReason.Custom, EBattleUiChild.Joystick, bVisible: true);
	}

	private void BindAxes()
	{
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoMoveForward", OnPhotoMoveForward);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoMoveRight", OnPhotoMoveRight);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoMoveUp", OnPhotoMoveUp);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoPitch", OnPhotoPitch);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoYaw", OnPhotoYaw);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoRoll", OnPhotoRoll);
		InputDistributeController.Instance.BindAxisIgnoreLimit("PhotoFov", OnPhotoFov);
	}

	private void UnbindAxes()
	{
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoMoveForward", OnPhotoMoveForward);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoMoveRight", OnPhotoMoveRight);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoMoveUp", OnPhotoMoveUp);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoPitch", OnPhotoPitch);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoYaw", OnPhotoYaw);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoRoll", OnPhotoRoll);
		InputDistributeController.Instance.UnBindAxisIgnoreLimit("PhotoFov", OnPhotoFov);
	}

	private void OnJoystickOwnerChanged(EPhotoJoystickOwner prev, EPhotoJoystickOwner next)
	{
		if (prev == EPhotoJoystickOwner.CameraMove)
		{
			ResetSnapshot();
		}
		if (next == EPhotoJoystickOwner.CameraMove)
		{
			ClearCharacterMoveAxis();
		}
		ApplyMoveControlByMode(Host?.CurrentMode);
		InputDistributeModel.Instance.RefreshInputDistributeTag();
	}

	private void ClearCharacterMoveAxis()
	{
		EventSystem.Instance.Emit(EEventName.ClearAxisInputCache, "MoveForward");
		EventSystem.Instance.Emit(EEventName.ClearAxisInputCache, "MoveRight");
	}

	private void ResetSnapshot()
	{
		RawSnapshot.MoveForward = 0f;
		RawSnapshot.MoveRight = 0f;
		RawSnapshot.MoveUp = 0f;
		RawSnapshot.Pitch = 0f;
		RawSnapshot.Yaw = 0f;
		RawSnapshot.Roll = 0f;
		RawSnapshot.Fov = 0f;
		Snapshot.MoveForward = 0f;
		Snapshot.MoveRight = 0f;
		Snapshot.MoveUp = 0f;
		Snapshot.Pitch = 0f;
		Snapshot.Yaw = 0f;
		Snapshot.Roll = 0f;
		Snapshot.Fov = 0f;
	}

	private void OnPhotoMoveForward(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsCameraMoveBlockedByUi())
		{
			RawSnapshot.MoveForward = value;
		}
	}

	private void OnPhotoMoveRight(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsMoveBlocked())
		{
			RawSnapshot.MoveRight = value;
		}
	}

	private void OnPhotoMoveUp(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsMoveBlocked())
		{
			RawSnapshot.MoveUp = value;
		}
	}

	private void OnPhotoPitch(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsInCursorMode())
		{
			RawSnapshot.Pitch = value;
		}
	}

	private void OnPhotoYaw(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsInCursorMode())
		{
			RawSnapshot.Yaw = value;
		}
	}

	private void OnPhotoRoll(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsCameraMoveBlockedByUi())
		{
			RawSnapshot.Roll = value;
		}
	}

	private void OnPhotoFov(string name, float value, InputIdentification inputIdentification)
	{
		if (value != 0f && !PhotoCameraUtil.IsInCursorMode())
		{
			RawSnapshot.Fov = value;
		}
	}
}
