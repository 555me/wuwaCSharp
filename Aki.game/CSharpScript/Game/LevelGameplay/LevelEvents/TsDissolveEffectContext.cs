namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class TsDissolveEffectContext : IEffectContext
{
	public string AssetPath { get; set; }

	public TsDissolveEffectContext(string assetPath)
	{
		AssetPath = assetPath;
	}
}
