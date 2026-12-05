using System.Collections.Generic;

public interface IActivityRewardViewData
{
	List<IActivityRewardDataPage> DataPageList { get; set; }

	EActivityRewardSource Source { get; set; }

	string? TitleTextId { get; set; }
}
