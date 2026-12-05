namespace CSharpScript.Game.LevelGamePlay.MusicGamePlay;

public interface IMusicGamePlayConfig
{
	float BgmOffset { get; set; }

	IBeatEntity[] Entities { get; set; }
}
