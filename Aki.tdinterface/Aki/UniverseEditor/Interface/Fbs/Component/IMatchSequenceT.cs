using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMatchSequenceT
{
	public EItemFoundationMatchType FoundationType { get; set; }

	public IVectorInfoT MatchPoint { get; set; }

	public string MatchSequence { get; set; }

	public IMatchSequenceT()
	{
		FoundationType = EItemFoundationMatchType.Branch;
		MatchPoint = null;
		MatchSequence = null;
	}
}
