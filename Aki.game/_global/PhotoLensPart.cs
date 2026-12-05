using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoLensPart : IPhotoSnapshotPart
{
	public float Fov;

	public float MoveOffsetX;

	public float MoveOffsetY;

	public float MoveOffsetZ;

	public float Pitch;

	public float Yaw;

	public float Roll;

	public PhotoCameraLensState ToLensState()
	{
		return new PhotoCameraLensState
		{
			Fov = Fov,
			MoveOffsetX = MoveOffsetX,
			MoveOffsetY = MoveOffsetY,
			MoveOffsetZ = MoveOffsetZ,
			Pitch = Pitch,
			Yaw = Yaw,
			Roll = Roll
		};
	}

	public void FromLensState(PhotoCameraLensState state)
	{
		Fov = state.Fov;
		MoveOffsetX = state.MoveOffsetX;
		MoveOffsetY = state.MoveOffsetY;
		MoveOffsetZ = state.MoveOffsetZ;
		Pitch = state.Pitch;
		Yaw = state.Yaw;
		Roll = state.Roll;
	}

	public void Capture()
	{
		PhotoCameraLogicComponent photoCameraComponent = PhotographController.Instance.GetPhotoCameraComponent<PhotoCameraLogicComponent>(EPhotoCameraComponent.Logic);
		if (photoCameraComponent != null)
		{
			FromLensState(photoCameraComponent.GetLensState());
		}
	}

	public void Apply()
	{
	}
}
