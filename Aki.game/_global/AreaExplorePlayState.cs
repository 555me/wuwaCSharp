using System.Collections.Generic;

public class AreaExplorePlayState : IAreaExplorePlayState
{
	public EExploreType ExploreType { get; set; }

	public List<EPlayPointState> PlayPointStateList { get; set; }
}
