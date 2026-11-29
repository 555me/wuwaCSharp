namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

internal class TsScreenEffectContext : IEffectContext
{
	public string AssetPath { get; set; }

	public TsScreenEffectContext(string assetPath)
	{
		AssetPath = assetPath;
	}
}
