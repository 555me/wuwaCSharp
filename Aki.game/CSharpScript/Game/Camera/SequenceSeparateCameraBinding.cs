using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

internal class SequenceSeparateCameraBinding
{
	public FName SequenceCameraTag
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public BP_CineCamera_C CineCamera { get; }

	public CameraModelInstance CameraModel { get; }

	public SequenceSeparateCameraBinding(FName sequenceCameraTag, BP_CineCamera_C cineCamera, CameraModelInstance cameraModel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SequenceCameraTag = sequenceCameraTag;
		CineCamera = cineCamera;
		CameraModel = cameraModel;
		base._002Ector();
	}
}
