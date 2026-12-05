namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoInputProcessorBase
{
	public virtual void OnEnter(IPhotoInputContext context)
	{
	}

	public virtual void OnExit(IPhotoInputContext context)
	{
	}

	public virtual void Process(IPhotoInputSnapshot raw, IPhotoInputContext context, IPhotoInputSnapshot @out)
	{
		@out.MoveForward = raw.MoveForward;
		@out.MoveRight = raw.MoveRight;
		@out.MoveUp = raw.MoveUp;
		@out.Pitch = raw.Pitch;
		@out.Yaw = raw.Yaw;
		@out.Roll = raw.Roll;
		@out.Fov = raw.Fov;
	}
}
