using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public interface IBrokenRockRingConfig
{
	int Id { get; set; }

	List<List<int>> InvalidBox { get; set; }

	int[] RandomBox { get; set; }

	int PerfectBox { get; set; }

	Dictionary<int, int> BonusRate { get; set; }

	int GoodScore { get; set; }

	int PerfectScore { get; set; }

	int BonusScore { get; set; }

	Dictionary<int, int> Speed { get; set; }

	int ColdTime { get; set; }

	int MultiBoxGroup { get; set; }

	int[] Offset { get; set; }

	bool IsAnticlockwise { get; set; }
}
