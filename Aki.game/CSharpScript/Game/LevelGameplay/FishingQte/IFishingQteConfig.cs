using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public interface IFishingQteConfig
{
	int Id { get; set; }

	List<int> RandomArea { get; set; }

	List<List<int>> InvalidArea { get; set; }

	int MaxScore { get; set; }

	int HitAreaScore { get; set; }

	int PerfectSize { get; set; }

	Dictionary<int, int> PerfectAppearRate { get; set; }

	int PerfectScore { get; set; }

	Dictionary<int, int> CursorSpeed { get; set; }

	int HitColdTime { get; set; }

	int ScoreUp { get; set; }

	int MultiBoxGroup { get; set; }

	List<float> HiddenInterval { get; set; }

	Dictionary<int, int> RouletteRotateSpeed { get; set; }

	int MistakeScore { get; set; }

	bool IsAnticlockwise { get; set; }

	string Comment { get; set; }

	int RefreshType { get; set; }
}
