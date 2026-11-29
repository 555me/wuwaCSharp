using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingAnimationBaseT
{
	public IVectorInfoT MatchPos { get; set; }

	public IVectorInfoT MatchRot { get; set; }

	public string MatchReferenceKey { get; set; }

	public ICategoryMatchingAnimationBaseT()
	{
		MatchPos = null;
		MatchRot = null;
		MatchReferenceKey = null;
	}
}
