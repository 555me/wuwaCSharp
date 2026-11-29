namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoInputContext : IPhotoInputContext
{
	public TsBaseCharacter? Character { get; set; }

	public PhotoCameraLogicComponent Logic { get; set; }
}
