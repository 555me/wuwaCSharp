using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IThrowFollowShooterInteractConfigT
{
	public float Radius { get; set; }

	public List<int> MatchIds { get; set; }

	public IVectorInfoT Offset { get; set; }

	public List<IConditionActionT> ArrivedConditionActions { get; set; }

	public List<IConditionActionT> LeavedConditionActions { get; set; }

	public byte NullMask { get; set; }

	public IThrowFollowShooterInteractConfigT()
	{
		Radius = 0f;
		MatchIds = null;
		Offset = null;
		ArrivedConditionActions = null;
		LeavedConditionActions = null;
		NullMask = 0;
	}
}
