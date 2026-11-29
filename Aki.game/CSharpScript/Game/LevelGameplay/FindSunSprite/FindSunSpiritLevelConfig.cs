using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite;

public class FindSunSpiritLevelConfig
{
	public int CurrentLevelId;

	public FindSunSpiritGrid[]? GridList;

	public int LevelWidth;

	public int LevelHeight;

	public List<int> SunSpiritStartGridIndices = new List<int>();

	public int SunSpiritEndIndex = -1;

	public int MaxJumpHeight = 1;

	public int MaxDropHeight = -1;

	public int MaxStep = -1;

	public List<FindSunSpiritModifier> ModifierList = new List<FindSunSpiritModifier>();
}
