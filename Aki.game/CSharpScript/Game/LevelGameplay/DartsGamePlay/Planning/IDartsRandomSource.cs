namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public interface IDartsRandomSource
{
	float NextUnitFloat();

	int NextInt(int maxExclusive);
}
