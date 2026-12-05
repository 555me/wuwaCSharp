using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingAnimationT
{
	public IVectorInfoT MatchPos { get; set; }

	public IVectorInfoT MatchRot { get; set; }

	public string MatchReferenceKey { get; set; }

	public string MatchSequence { get; set; }

	public IVectorInfoT MatchSequenceOffset { get; set; }

	public ICategoryMatchingAnimationT()
	{
		MatchPos = null;
		MatchRot = null;
		MatchReferenceKey = null;
		MatchSequence = null;
		MatchSequenceOffset = null;
	}
}
