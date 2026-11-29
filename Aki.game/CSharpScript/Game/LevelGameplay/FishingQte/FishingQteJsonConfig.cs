using System.Collections.Generic;
using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteJsonConfig : IFishingQteConfig
{
	public int Id { get; set; }

	public List<int> RandomArea { get; set; }

	public List<List<int>> InvalidArea { get; set; }

	public int MaxScore { get; set; }

	public int HitAreaScore { get; set; }

	public int PerfectSize { get; set; }

	[JsonConverter(typeof(IntMapStringConverter))]
	public Dictionary<int, int> PerfectAppearRate { get; set; }

	public int PerfectScore { get; set; }

	[JsonConverter(typeof(IntMapStringConverter))]
	public Dictionary<int, int> CursorSpeed { get; set; }

	public int HitColdTime { get; set; }

	public int ScoreUp { get; set; }

	public int MultiBoxGroup { get; set; }

	public List<float> HiddenInterval { get; set; }

	[JsonConverter(typeof(IntMapStringConverter))]
	public Dictionary<int, int> RouletteRotateSpeed { get; set; }

	public int MistakeScore { get; set; }

	public bool IsAnticlockwise { get; set; }

	public string Comment { get; set; }

	public int RefreshType { get; set; }
}
