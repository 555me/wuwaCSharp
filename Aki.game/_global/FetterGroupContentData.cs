using System;

public class FetterGroupContentData
{
	public int Index;

	public int CurrentSelectIndex;

	public VisionFetterRecommendInfo? VisionFetterRecommendInfo;

	public Action<FetterGroupContentData>? ClickCallBack;
}
