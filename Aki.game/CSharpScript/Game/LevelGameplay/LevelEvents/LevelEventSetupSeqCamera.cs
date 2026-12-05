using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetupSeqCamera : LevelEventBase
{
	public LevelEventSetupSeqCamera(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null || CameraModel.Instance.MainModel.CameraMode != ECustomCameraMode.Sequence)
		{
			return;
		}
		ActionSetSeqCameraTransform actionSetSeqCameraTransform = inParams as ActionSetSeqCameraTransform;
		BP_CineCamera_C cineCamera = ((Entity)CameraController.Instance.MainModel.SequenceCamera).GetComponent<SequenceCameraDisplayComponent>().CineCamera;
		UCameraComponent cameraComponent = ((ACameraActor)cineCamera).CameraComponent;
		UCineCameraComponent val = (UCineCameraComponent)(object)((cameraComponent is UCineCameraComponent) ? cameraComponent : null);
		if (ObjectUtils.IsValid((UObject)(object)cineCamera))
		{
			FTransformDouble val2 = actionSetSeqCameraTransform.Transform.ToUeTransform();
			ActorExtensions.D_K2_SetActorTransform((AActor)(object)cineCamera, ref val2, false, (FHitResult)null, false);
			if (actionSetSeqCameraTransform.Aperture.HasValue)
			{
				val.CurrentAperture = actionSetSeqCameraTransform.Aperture.Value;
			}
			if (actionSetSeqCameraTransform.FocalLength.HasValue)
			{
				val.CurrentFocalLength = actionSetSeqCameraTransform.FocalLength.Value;
			}
			if (actionSetSeqCameraTransform.FocusDistance.HasValue)
			{
				val.FocusSettings.ManualFocusDistance = actionSetSeqCameraTransform.FocusDistance.Value;
			}
		}
	}
}
