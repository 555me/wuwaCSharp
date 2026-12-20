namespace CSharpScript.Game.Module.BattleUi;

public interface IPreLoad
{
	string ResourceId { get; }

	int PreloadCount { get; }

	int PreloadCountForLowMemory { get; }
}
