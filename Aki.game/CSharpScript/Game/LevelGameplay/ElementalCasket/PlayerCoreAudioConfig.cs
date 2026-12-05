namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class PlayerCoreAudioConfig
{
	public readonly string WhooshEventName;

	public readonly string LoopEventName;

	public PlayerCoreAudioConfig(string WhooshEventName, string LoopEventName)
	{
		this.WhooshEventName = WhooshEventName;
		this.LoopEventName = LoopEventName;
	}
}
