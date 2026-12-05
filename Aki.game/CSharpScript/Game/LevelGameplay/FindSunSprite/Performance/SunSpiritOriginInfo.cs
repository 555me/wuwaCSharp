namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance;

public class SunSpiritOriginInfo : ISunSpiritOriginInfo
{
	public EntityHandle EntityHandle { get; set; }

	public Transform Transform { get; set; }

	public int DisableMoveHandle { get; set; }

	public int DisableMoveTickHandle { get; set; }
}
