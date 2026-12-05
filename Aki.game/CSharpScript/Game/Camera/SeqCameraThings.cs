using System;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SeqCameraThings
{
	public FVectorDouble CameraLocation = Vector.Create().ToUeVector(false);

	public FRotator CameraRotation = Rotator.Create().ToUeRotator();

	public FVectorDouble CameraScale = Vector.Create().ToUeVector(false);

	public Nullable OriginRootTransform;

	public bool ConstrainAspectRatio;

	public float CurrentAperture;

	public float CurrentFocalLength;

	public FCameraFocusSettings? FocusSettings;

	public FCameraLensSettings? LensSettings;

	public float FieldOfView;

	public SeqCameraThings()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
	}
}
