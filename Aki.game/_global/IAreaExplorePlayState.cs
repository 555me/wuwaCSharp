using System.Collections.Generic;

public interface IAreaExplorePlayState
{
	EExploreType ExploreType { get; set; }

	List<EPlayPointState> PlayPointStateList { get; set; }
}
