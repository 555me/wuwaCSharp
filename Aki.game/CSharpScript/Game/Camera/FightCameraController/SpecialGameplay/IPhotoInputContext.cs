namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public interface IPhotoInputContext
{
	TsBaseCharacter? Character { get; }

	PhotoCameraLogicComponent Logic { get; }
}
