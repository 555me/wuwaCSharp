namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class TsSwitchEffectStateContext : IEffectContext
{
	public string AssetPath { get; set; }

	public TsSwitchEffectStateContext(string assetPath)
	{
		AssetPath = assetPath;
	}
}
