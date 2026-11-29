using System.Collections.Generic;

public class NpcInterestLookAtParamGroupImpl : INpcInterestLookAtParamGroup
{
	public string Key { get; set; }

	public IList<int> PbDataIds { get; set; }

	public IList<INpcInterestLookAtParam> Params { get; set; }
}
