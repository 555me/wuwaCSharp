namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class TsMpcEffectContext : IEffectContext
{
	public string AssetPath { get; set; }

	public TsMpcEffectContext(string assetPath)
	{
		AssetPath = assetPath;
	}
}
