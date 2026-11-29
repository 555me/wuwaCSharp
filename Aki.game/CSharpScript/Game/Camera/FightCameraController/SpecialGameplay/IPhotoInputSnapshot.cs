namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public interface IPhotoInputSnapshot
{
	float MoveForward { get; set; }

	float MoveRight { get; set; }

	float MoveUp { get; set; }

	float Pitch { get; set; }

	float Yaw { get; set; }

	float Roll { get; set; }

	float Fov { get; set; }
}
