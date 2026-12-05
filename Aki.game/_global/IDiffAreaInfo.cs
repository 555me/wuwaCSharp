internal interface IDiffAreaInfo
{
	ESurvivorsLevelDiff Diff { get; set; }

	int LowerBoundLevelId { get; set; }

	float LowerBoundPosY { get; set; }
}
