using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class AccumulatedScoreData
{
	public List<IAccumulatedScoreLineData>? DetailScoreDataList;

	public List<IAccumulatedScoreLineData>? TotalScoreDataList;

	public int CurScore;

	public int MaxScore;
}
