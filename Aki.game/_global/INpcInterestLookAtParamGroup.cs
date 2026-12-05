using System.Collections.Generic;

public interface INpcInterestLookAtParamGroup
{
	string Key { get; set; }

	IList<int> PbDataIds { get; set; }

	IList<INpcInterestLookAtParam> Params { get; set; }
}
