using System.Collections.Generic;

public class ActivityCategoryTabData : IActivityCategoryTabData
{
	public bool IsLineType { get; set; }

	public int? Id { get; set; }

	public string TextId { get; set; }

	public string IconPath { get; set; }

	public List<ActivityBaseData> Activities { get; set; }
}
