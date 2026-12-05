using System;
using System.Collections.Generic;

public interface IActivityRewardDataPage
{
	string? TabName { get; set; }

	List<IActivityRewardData> DataList { get; set; }

	string? TabTips { get; set; }

	Action<int>? TabExtraFunction { get; set; }
}
