using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMismatchSequenceT
{
	public EItemFoundationMatchType FoundationType { get; set; }

	public string MatchSequence { get; set; }

	public IMismatchSequenceT()
	{
		FoundationType = EItemFoundationMatchType.Branch;
		MatchSequence = null;
	}
}
