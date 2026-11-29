namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance;

public interface ISunSpiritOriginInfo
{
	EntityHandle EntityHandle { get; set; }

	Transform Transform { get; set; }

	int DisableMoveHandle { get; set; }

	int DisableMoveTickHandle { get; set; }
}
