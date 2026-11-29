using System.Collections.Generic;

public interface IActivityCategoryTabData
{
	bool IsLineType { get; set; }

	int? Id { get; set; }

	string TextId { get; set; }

	string IconPath { get; set; }

	List<ActivityBaseData> Activities { get; set; }
}
