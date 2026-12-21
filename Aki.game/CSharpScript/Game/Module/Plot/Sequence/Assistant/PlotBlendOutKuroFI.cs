using System;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

internal sealed class PlotBlendOutKuroFI
{
	private const string DisableReason = "PlotSequenceBlendOut";

	private APlayerCameraManager? CameraManager;

	public void TryBegin(SequenceModel model)
	{
		if (!model.IsViewTargetControl || model.EnablingUiBlend)
		{
			return;
		}
		PlaySequenceData? config = model.Config;
		if (config != null && config.KeepCamera == true)
		{
			return;
		}
		BP_SequenceData_C? sequenceData = model.SequenceData;
		if (sequenceData == null || !(sequenceData.CameraBlendOutTime > 0f) || UKismetSystemLibrary.GetConsoleVariableIntValue("r.KuroFI.Enable") != 1 || !GameSettingsDeviceRender.Instance.IsSupportedAFME)
		{
			return;
		}
		CameraModelInstance mainModel = CameraController.Instance.MainModel;
		UCameraComponent currentCameraComponent = mainModel.CurrentCameraComponent;
		APlayerCameraManager playerCameraManager = mainModel.PlayerCameraManager;
		if (mainModel.CameraMode == ECustomCameraMode.Sequence && playerCameraManager != null && ((UnrealObject)playerCameraManager).IsValid() && currentCameraComponent != null && ((UnrealObject)currentCameraComponent).IsValid() && HasBlackBars(playerCameraManager, currentCameraComponent))
		{
			if (CameraManager == null)
			{
				GameSettingsDeviceRender.Instance.TemporaryDisableAFME("PlotSequenceBlendOut");
			}
			CameraManager = playerCameraManager;
		}
	}

	private static bool HasBlackBars(APlayerCameraManager manager, UCameraComponent camera)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		APlayerController pCOwner = manager.PCOwner;
		if (pCOwner == null || !((UnrealObject)pCOwner).IsValid())
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		pCOwner.GetViewportSize(ref num, ref num2);
		FVector2D viewSizeOverride = manager.ViewSizeOverride;
		if (viewSizeOverride.X > 0f && viewSizeOverride.Y > 0f)
		{
			num = (int)Math.Floor((float)num * viewSizeOverride.X + 0.5f);
			num2 = (int)Math.Floor((float)num2 * viewSizeOverride.Y + 0.5f);
		}
		if (num <= 0 || num2 <= 0)
		{
			return false;
		}
		if (camera.bConstrainAspectRatio && Math.Abs((float)num / (float)num2 - camera.AspectRatio) > 0.01f)
		{
			return true;
		}
		if (pCOwner.PlayerCameraManager != manager || pCOwner.GetPlayerCameraManagerCount() != 1)
		{
			return false;
		}
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		ULGUICanvas val = ((uiRootItem != null && ((UnrealObject)uiRootItem).IsValid()) ? uiRootItem.GetRootCanvas() : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		FIntPoint viewportSize = val.GetViewportSize();
		if (viewportSize.X > 2 && viewportSize.Y > 2)
		{
			if (viewportSize.X != num || viewportSize.Y >= num2)
			{
				if (viewportSize.Y == num2)
				{
					return viewportSize.X < num;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public void Update()
	{
		if (CameraManager == null)
		{
			return;
		}
		CameraModelInstance mainModel = CameraController.Instance.MainModel;
		if (((UnrealObject)CameraManager).IsValid() && mainModel.PlayerCameraManager == CameraManager && mainModel.CameraMode != ECustomCameraMode.Sequence)
		{
			AActor target = CameraManager.PendingViewTarget.Target;
			if (target != null && target == mainModel.CurrentCameraActor)
			{
				UCameraComponent currentCameraComponent = mainModel.CurrentCameraComponent;
				if (currentCameraComponent != null && ((UnrealObject)currentCameraComponent).IsValid() && !currentCameraComponent.bConstrainAspectRatio)
				{
					return;
				}
			}
		}
		Release();
	}

	public void Release()
	{
		if (CameraManager != null)
		{
			CameraManager = null;
			GameSettingsDeviceRender.Instance.CancelTemporaryDisableAFME("PlotSequenceBlendOut");
		}
	}
}
