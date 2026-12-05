using System;
using System.Collections.Generic;

public class RecommendItemData
{
	public int AttrId;

	public int AddType;

	public List<VisionSelectRecommendData> CurrentSelectArray = new List<VisionSelectRecommendData>();

	public string UsageText = "";

	public int Type;

	public Action<RecommendItemData>? OnSelectCallBack;
}
