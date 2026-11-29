using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class TagIdRule
{
	public List<int> RequireTags = new List<int>();

	public List<int> BanTags = new List<int>();

	public bool LastReached;
}
