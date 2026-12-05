using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAdsorptionMatchingAnimationT
{
	public IVectorInfoT MatchPos { get; set; }

	public IVectorInfoT MatchRot { get; set; }

	public string MatchReferenceKey { get; set; }

	public string MoveCurve { get; set; }

	public IAdsorptionMatchingAnimationT()
	{
		MatchPos = null;
		MatchRot = null;
		MatchReferenceKey = null;
		MoveCurve = null;
	}
}
