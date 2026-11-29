using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Capability;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.LevelplayCapability;

public class DragActorPlayCapability : CSharpScript.Game.Capability.Capability
{
	public DragActorPlayCapability(ICapabilityGameObject? ownerGameObject = null)
		: base(ownerGameObject)
	{
	}

	public override void Setup()
	{
	}

	public override void PreTick(float deltaMilliseconds)
	{
	}

	public override void TickActive(float deltaMilliseconds)
	{
	}

	public override bool ShouldActivate()
	{
		return (OwnerGameObject?.GetCapabilityData<DragActorPlayCameraConfigDataComponent>(typeof(DragActorPlayCameraConfigDataComponent)))?.CameraConfig != null;
	}

	public override bool ShouldDeactivate()
	{
		return false;
	}

	public override void OnActivated()
	{
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		DragActorPlayCameraConfigDataComponent dragActorPlayCameraConfigDataComponent = OwnerGameObject?.GetCapabilityData<DragActorPlayCameraConfigDataComponent>(typeof(DragActorPlayCameraConfigDataComponent));
		if (dragActorPlayCameraConfigDataComponent?.CameraConfig == null)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] OnActivated: CameraConfig 未注入，跳过", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SceneCameraPlayerComponent sceneCameraPlayerComponent = CameraModel.Instance.GetSeparateCameraModel()?.SceneCamera?.PlayerComponent;
		if (sceneCameraPlayerComponent == null)
		{
			Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] OnActivated: SceneCamera.PlayerComponent 不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Vector val = Vector.Create();
		val.Set((double)dragActorPlayCameraConfigDataComponent.CameraConfig.CenterPos.X.GetValueOrDefault(), (double)dragActorPlayCameraConfigDataComponent.CameraConfig.CenterPos.Y.GetValueOrDefault(), (double)dragActorPlayCameraConfigDataComponent.CameraConfig.CenterPos.Z.GetValueOrDefault());
		Rotator val2 = Rotator.Create();
		val2.Set(dragActorPlayCameraConfigDataComponent.CameraConfig.CenterRot.Y.GetValueOrDefault(), dragActorPlayCameraConfigDataComponent.CameraConfig.CenterRot.Z.GetValueOrDefault(), dragActorPlayCameraConfigDataComponent.CameraConfig.CenterRot.X.GetValueOrDefault());
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Fov", dragActorPlayCameraConfigDataComponent.CameraConfig.Fov);
		buffer[1] = ("FadeIn", dragActorPlayCameraConfigDataComponent.CameraConfig.FadeInTime);
		instance.Info((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] EnterFixSceneSubCamera", (ReadOnlySpan<(string, object)>)buffer);
		OperationRestrictUtils.Instance.SetOperationRestrictByOption((SetPlayerOperationRestriction)new IDisableAllPlayerOperation
		{
			Type = (EPlayerOperationType)1
		});
		sceneCameraPlayerComponent.EnterFixSceneSubCamera(val, val2, dragActorPlayCameraConfigDataComponent.CameraConfig.Fov, dragActorPlayCameraConfigDataComponent.CameraConfig.FadeInTime, dragActorPlayCameraConfigDataComponent.CameraConfig.FadeOutTime, ESceneSubCameraType.Fix, () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			OperationRestrictUtils.Instance.SetOperationRestrictByOption((SetPlayerOperationRestriction)new IEnableAllPlayerOperation
			{
				Type = (EPlayerOperationType)0
			});
			if (GetState() != CapabilityCommonDefine.ECapabilityState.Active)
			{
				Log.Instance.Error((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] Camera Entered, 但状态不是 Active，跳过", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				SplineConstrainedDragController.Instance.OpenSplineConstrainedDragView();
				Log.Instance.Info((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] Camera Entered, OpenSplineConstrainedDragView", default(ReadOnlySpan<(string, object)>));
			}
		}, (EViewTargetBlendFunction)0, 0f, (EViewTargetBlendFunction)0, 0f, false, null, false, null, "DragActorPlayCapability.OnActivated", null, null, null, enableInPlotMode: false, mustCallback: true);
	}

	public override void OnDeactivated()
	{
		SplineConstrainedDragController.Instance.CloseSplineConstrainedDragView();
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance?.MainModel?.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null)
		{
			DragActorPlayCameraConfigDataComponent? dragActorPlayCameraConfigDataComponent = OwnerGameObject?.GetCapabilityData<DragActorPlayCameraConfigDataComponent>(typeof(DragActorPlayCameraConfigDataComponent));
			float? num;
			if (dragActorPlayCameraConfigDataComponent == null)
			{
				num = null;
			}
			else
			{
				IFixedCameraConfig? cameraConfig = dragActorPlayCameraConfigDataComponent.CameraConfig;
				num = ((cameraConfig != null) ? new float?(cameraConfig.FadeOutTime) : ((float?)null));
			}
			float? fadeInTime = num;
			fightCameraLogicComponent.RestoreCameraFromAdjust(fadeInTime);
		}
		else
		{
			LogError("OnDeactivated", "FightCamera.LogicComponent 不存在");
		}
	}

	private void LogError(string stage, object err)
	{
		if (err is Exception ex)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("stage", stage);
			buffer[1] = ("error", ex.Message);
			instance.ErrorWithStack((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] 异常", ex, (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("stage", stage);
			buffer2[1] = ("error", err);
			instance2.Error((ELogModule)346, (ELogAuthor)73, "[DragActorPlayCapability] 异常", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}
}
