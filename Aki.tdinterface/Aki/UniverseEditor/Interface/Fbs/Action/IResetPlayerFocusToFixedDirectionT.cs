using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerFocusToFixedDirectionT
{
	public EResetPlayerFocusType Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public IResetPlayerFocusToFixedDirectionT()
	{
		Type = EResetPlayerFocusType.ResetToDefaultDirection;
		Direction = null;
	}
}
