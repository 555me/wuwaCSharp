using System.Collections.Generic;

public interface IUpdatePlayerParams
{
	int PlayerId { get; set; }

	ETeamGroupType CurrentGroupType { get; set; }

	IList<IUpdateGroupParams> Groups { get; set; }
}
