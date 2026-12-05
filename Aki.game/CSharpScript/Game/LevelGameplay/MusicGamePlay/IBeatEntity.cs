namespace CSharpScript.Game.LevelGamePlay.MusicGamePlay;

public interface IBeatEntity
{
	string Archetype { get; set; }

	IBeatData[] Data { get; set; }
}
