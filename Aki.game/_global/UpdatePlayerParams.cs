using System.Collections.Generic;

public class UpdatePlayerParams : IUpdatePlayerParams
{
	public int PlayerId { get; set; }

	public ETeamGroupType CurrentGroupType { get; set; }

	public IList<IUpdateGroupParams> Groups { get; set; }
}
