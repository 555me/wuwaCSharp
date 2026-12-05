namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoInputProcessorSelfie : PhotoInputProcessorBase
{
	public override void Process(IPhotoInputSnapshot raw, IPhotoInputContext context, IPhotoInputSnapshot @out)
	{
		base.Process(raw, context, @out);
		@out.MoveForward = 0f;
		@out.MoveRight = 0f;
		@out.MoveUp = 0f;
	}
}
