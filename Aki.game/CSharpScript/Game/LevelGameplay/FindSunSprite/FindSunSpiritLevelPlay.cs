using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite;

public class FindSunSpiritLevelPlay
{
	public int CurrentStep;

	public int SelectedModifierIndex;

	public List<FindSunSpiritGrid> GridList = new List<FindSunSpiritGrid>();

	public HashSet<int> SunSpiritIndexSet = new HashSet<int>();

	public int SunSpiritNum;
}
