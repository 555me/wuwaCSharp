namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface IElementalFieldVolume
{
	bool ContainsPoint(Vector point);

	bool IntersectsSegment(Vector a, Vector b);

	void DebugDraw();
}
