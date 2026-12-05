using System;
using System.Collections.Generic;

public class ActivityRewardDataPage : IActivityRewardDataPage
{
	public string? TabName { get; set; }

	public List<IActivityRewardData> DataList { get; set; }

	public string? TabTips { get; set; }

	public Action<int>? TabExtraFunction { get; set; }
}
