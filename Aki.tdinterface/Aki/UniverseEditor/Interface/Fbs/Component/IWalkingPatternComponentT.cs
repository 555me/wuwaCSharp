using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWalkingPatternComponentT
{
	public bool Disabled { get; set; }

	public int SplineEntityId { get; set; }

	public int EndEntityId { get; set; }

	public TVarRefUnion ScoreVar { get; set; }

	public float SpineEffectExistDuration { get; set; }

	public string ReplaySpineEffect { get; set; }

	public IWalkingPatternStayAwayConfigT StayAwayFailConfig { get; set; }

	public byte NullMask { get; set; }

	public IWalkingPatternComponentT()
	{
		Disabled = false;
		SplineEntityId = 0;
		EndEntityId = 0;
		ScoreVar = null;
		SpineEffectExistDuration = 0f;
		ReplaySpineEffect = null;
		StayAwayFailConfig = null;
		NullMask = 0;
	}
}
