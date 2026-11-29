using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraPhotographerComponent : UiCameraComponent
{
	private TsPhotographer? Photographer;

	protected override void OnEnterMode()
	{
		InitializePhotographer();
		if (Owner.CameraActor != null)
		{
			Photographer?.ActivateCamera((ACineCameraActor)(object)Owner.CameraActor);
		}
	}

	protected override void OnExitMode()
	{
		Photographer?.DeactivateCamera();
		DestroyPhotographer();
	}

	public void SetActorTransform(FTransformDouble transform)
	{
		TsPhotographer? photographer = Photographer;
		if (photographer != null)
		{
			ActorExtensions.D_K2_SetActorTransform((AActor)(object)photographer, ref transform, false, (FHitResult)null, false);
		}
	}

	public void SetActorRotation(FRotator rotation)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TsPhotographer? photographer = Photographer;
		if (photographer != null)
		{
			((AActor)photographer).K2_SetActorRotation(rotation, false);
		}
	}

	public void SetPlayerSourceLocation(FVectorDouble location)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Photographer?.SetPlayerSourceLocation(location);
	}

	public void SetCameraInitializeTransform(FTransformDouble transform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Photographer?.SetCameraInitializeTransform(transform);
	}

	public FTransformDouble GetCameraInitializeTransform()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Photographer?.GetCameraInitializeTransform() ?? new FTransformDouble();
	}

	public void SetCameraInitializeFov(int fieldOfView)
	{
		Photographer?.SetCameraInitializeFov(fieldOfView);
	}

	public float GetCameraInitialFov()
	{
		return Photographer?.GetCameraInitializeFov() ?? 0f;
	}

	public void SetCameraArmTargetOffset(FVectorDouble location, bool isInit = false)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Photographer?.SetCameraArmTargetOffset(location, isInit);
	}

	public void AddCameraArmPitchInput(float value)
	{
		Photographer?.AddCameraArmPitchInput(value);
	}

	public void AddCameraArmYawInput(float value)
	{
		Photographer?.AddCameraArmYawInput(value);
	}

	public void SetCameraArmRoll(float value)
	{
		Photographer?.SetCameraArmRoll(value);
	}

	public void SetSpringArmLength(float length)
	{
		if (Photographer?.CameraArm != null)
		{
			Photographer.CameraArm.TargetArmLength = length;
		}
	}

	public void MoveUp(float value)
	{
		Photographer?.MoveUp(value);
	}

	public void MoveRight(float value)
	{
		Photographer?.MoveRight(value);
	}

	public void MoveForward(float value)
	{
		Photographer?.MoveForward(value);
	}

	public void SetFov(int fieldOfView)
	{
		Photographer?.SetFov(fieldOfView);
	}

	public float GetFov()
	{
		return Photographer?.GetFov() ?? 0f;
	}

	public void ResetCamera()
	{
		Photographer?.ResetCamera();
	}

	public void SetCameraLUT(string texturePath)
	{
		Photographer?.SetCameraLUT(texturePath);
	}

	private void InitializePhotographer()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		TsPhotographer? photographer = Photographer;
		if (photographer == null || !((UnrealObject)photographer).IsValid())
		{
			FQuat val = new FQuat(0f, 0f, 0f, 0f);
			FVector val2 = new FVector(0f);
			FVector val3 = new FVector(1f, 1f, 1f);
			FTransform val4 = new FTransform(ref val, ref val2, ref val3);
			Photographer = UGameplayStatics.BeginDeferredActorSpawnFromClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(TsPhotographer.StaticClass()), ref val4, (ESpawnActorCollisionHandlingMethod)0, (AActor)null) as TsPhotographer;
			if (Photographer != null)
			{
				((AActor)Photographer).SetTickableWhenPaused(true);
				UGameplayStatics.FinishSpawningActor((AActor)(object)Photographer, ref val4);
				Photographer.Initialize();
			}
		}
	}

	private void DestroyPhotographer()
	{
		TsPhotographer? photographer = Photographer;
		if (photographer != null && ((UnrealObject)photographer).IsValid())
		{
			ActorSystem.Instance.Put("UiCameraPhotographerComponent.Destroy", (AActor)(object)Photographer, (TClearFunction)null);
		}
		Photographer = null;
	}
}
