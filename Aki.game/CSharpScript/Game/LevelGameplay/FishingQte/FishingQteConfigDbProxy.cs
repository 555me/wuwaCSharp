using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class FishingQteConfigDbProxy : IFishingQteConfig
{
	public int Id { get; set; }

	public List<int> RandomArea { get; set; }

	public List<List<int>> InvalidArea { get; set; }

	public int MaxScore { get; set; }

	public int HitAreaScore { get; set; }

	public int PerfectSize { get; set; }

	public Dictionary<int, int> PerfectAppearRate { get; set; }

	public int PerfectScore { get; set; }

	public Dictionary<int, int> CursorSpeed { get; set; }

	public int HitColdTime { get; set; }

	public int ScoreUp { get; set; }

	public int MultiBoxGroup { get; set; }

	public List<float> HiddenInterval { get; set; }

	public Dictionary<int, int> RouletteRotateSpeed { get; set; }

	public int MistakeScore { get; set; }

	public bool IsAnticlockwise { get; set; }

	public string Comment { get; set; }

	public int RefreshType { get; set; }

	public FishingQteConfigDbProxy(FishingQteConfig config)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Id = config.Id;
		RandomArea = new List<int>(config.RandomArea());
		InvalidArea = new List<List<int>>(config.InvalidAreaLength);
		foreach (IntArray item in config.InvalidAreaIter())
		{
			IntArray current = item;
			InvalidArea.Add(new List<int>(current.GetArrayIntArray()));
		}
		MaxScore = config.MaxScore;
		HitAreaScore = config.HitAreaScore;
		PerfectSize = config.PerfectSize;
		PerfectAppearRate = config.PerfectAppearRate();
		PerfectScore = config.PerfectScore;
		CursorSpeed = config.CursorSpeed();
		HitColdTime = config.HitColdTime;
		ScoreUp = config.ScoreUp;
		MultiBoxGroup = config.MultiBoxGroup;
		HiddenInterval = new List<float>(config.HiddenInterval());
		RouletteRotateSpeed = config.RouletteRotateSpeed();
		MistakeScore = config.MistakeScore;
		IsAnticlockwise = config.IsAnticlockwise;
		Comment = config.Comment;
		RefreshType = config.RefreshType;
	}
}
