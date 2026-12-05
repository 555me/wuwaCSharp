using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraSequenceHandleData : UiCameraConfigHandleData
{
	private SeqCameraThings? SequenceCameraData;

	private UCineCameraComponent? ReplaceCameraComponent;

	private string SequenceHandleName = string.Empty;

	private float SequenceFocalRegion;

	private float? SequencePostProcessBlendWeight;

	internal void SetSequenceCameraData(SeqCameraThings sequenceCameraData)
	{
		SequenceCameraData = sequenceCameraData;
		SequenceHandleName = GetHandleName();
		SequenceFocalRegion = 0f;
		SequencePostProcessBlendWeight = null;
	}

	internal void ClearSequenceCameraData()
	{
		SequenceCameraData = null;
		SequenceHandleName = string.Empty;
		SequenceFocalRegion = 0f;
		SequencePostProcessBlendWeight = null;
		ReplaceCameraComponent = null;
	}

	internal bool RefreshCameraSequenceData(ACameraActor? cameraActor, UCineCameraComponent? cameraComponent)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid() || cameraComponent == null || !((UnrealObject)cameraComponent).IsValid())
		{
			return false;
		}
		SeqCameraThings sequenceCameraData = new SeqCameraThings
		{
			CameraLocation = ((AActor)cameraActor).D_K2_GetActorLocation(),
			CameraRotation = ((AActor)cameraActor).K2_GetActorRotation(),
			FieldOfView = ((UCameraComponent)cameraComponent).FieldOfView,
			FocusSettings = cameraComponent.FocusSettings,
			CurrentAperture = cameraComponent.CurrentAperture,
			CurrentFocalLength = cameraComponent.CurrentFocalLength
		};
		SetSequenceCameraData(sequenceCameraData);
		SequenceFocalRegion = cameraComponent.CurrentFocalRegion;
		SequencePostProcessBlendWeight = ((UCameraComponent)cameraComponent).PostProcessBlendWeight;
		return true;
	}

	public SeqCameraThings? GetSequenceCameraData()
	{
		if (SequenceHandleName != GetHandleName())
		{
			return null;
		}
		return SequenceCameraData;
	}

	public override bool Refresh(UiCameraModel model)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (SequenceHandleName != GetHandleName())
		{
			ClearSequenceCameraData();
		}
		if (!RefreshConfigData(model))
		{
			return false;
		}
		ReplaceCameraComponent = FindReplaceCameraComponent();
		if ((UnrealScriptStructProxy)(object)CameraSettings == (UnrealScriptStructProxy)null || SequenceCameraData == null)
		{
			return false;
		}
		RefreshCommonCameraData(CameraSettings);
		Location = SequenceCameraData.CameraLocation;
		Rotation = SequenceCameraData.CameraRotation;
		ArmLength = 0f;
		ArmOffsetLocation = FVectorDouble.ZeroVector;
		ArmOffsetRotation = FRotator.ZeroRotator;
		ArmCollisionTest = false;
		FieldOfView = SequenceCameraData.FieldOfView;
		FCameraFocusSettings? focusSettings = SequenceCameraData.FocusSettings;
		FocalDistance = ((focusSettings != null) ? focusSettings.ManualFocusDistance : CameraSettings.FocalDistance);
		Aperture = SequenceCameraData.CurrentAperture;
		FocalRegion = SequenceFocalRegion;
		if (SequencePostProcessBlendWeight.HasValue)
		{
			PostProcessBlendWeight = SequencePostProcessBlendWeight.Value;
		}
		else
		{
			UCineCameraComponent? replaceCameraComponent = ReplaceCameraComponent;
			if (replaceCameraComponent != null && ((UnrealObject)replaceCameraComponent).IsValid())
			{
				PostProcessBlendWeight = ((UCameraComponent)ReplaceCameraComponent).PostProcessBlendWeight;
			}
		}
		return true;
	}

	private UCineCameraComponent? FindReplaceCameraComponent()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		string text = CameraSettings?.ReplaceCameraTag;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClassWithTag((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(ACineCameraActor.StaticClass()), FNameUtil.GetDynamicFName(text).Value, ref val);
		if (val == null || val.Num() <= 0)
		{
			return null;
		}
		AActor val2 = val.Get(0);
		AActor obj = ((val2 is ACineCameraActor) ? val2 : null);
		if (obj == null)
		{
			return null;
		}
		return ((ACineCameraActor)obj).GetCineCameraComponent();
	}
}
