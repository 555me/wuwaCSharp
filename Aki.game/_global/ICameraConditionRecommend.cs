using System.Collections.Generic;

public interface ICameraConditionRecommend
{
	HashSet<int> FilterIds { get; set; }

	HashSet<int> FrameIds { get; set; }
}
