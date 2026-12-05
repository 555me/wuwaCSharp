namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoInputSnapshot : IPhotoInputSnapshot
{
	public float MoveForward { get; set; }

	public float MoveRight { get; set; }

	public float MoveUp { get; set; }

	public float Pitch { get; set; }

	public float Yaw { get; set; }

	public float Roll { get; set; }

	public float Fov { get; set; }
}
