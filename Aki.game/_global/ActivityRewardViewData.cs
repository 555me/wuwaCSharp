using System.Collections.Generic;

public class ActivityRewardViewData : IActivityRewardViewData
{
	public List<IActivityRewardDataPage> DataPageList { get; set; }

	public EActivityRewardSource Source { get; set; }

	public string? TitleTextId { get; set; }
}
