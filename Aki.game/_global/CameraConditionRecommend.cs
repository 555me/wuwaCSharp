using System.Collections.Generic;

public class CameraConditionRecommend : ICameraConditionRecommend
{
	public HashSet<int> FilterIds { get; set; }

	public HashSet<int> FrameIds { get; set; }
}
