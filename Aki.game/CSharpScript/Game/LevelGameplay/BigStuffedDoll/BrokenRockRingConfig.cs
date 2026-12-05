using System.Collections.Generic;
using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class BrokenRockRingConfig : IBrokenRockRingConfig
{
	public int Id { get; set; }

	public List<List<int>> InvalidBox { get; set; }

	public int[] RandomBox { get; set; }

	public int PerfectBox { get; set; }

	[JsonConverter(typeof(IntMapStringConverter))]
	public Dictionary<int, int> BonusRate { get; set; }

	public int GoodScore { get; set; }

	public int PerfectScore { get; set; }

	public int BonusScore { get; set; }

	[JsonConverter(typeof(IntMapStringConverter))]
	public Dictionary<int, int> Speed { get; set; }

	public int ColdTime { get; set; }

	public int MultiBoxGroup { get; set; }

	public int[] Offset { get; set; }

	public bool IsAnticlockwise { get; set; }
}
