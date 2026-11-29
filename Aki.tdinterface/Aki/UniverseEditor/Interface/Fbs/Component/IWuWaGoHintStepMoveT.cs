using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoHintStepMoveT
{
	public EWuWaGoHintStepType Type { get; set; }

	public IVectorInfoT Position { get; set; }

	public IWuWaGoHintStepMoveT()
	{
		Type = EWuWaGoHintStepType.Move;
		Position = null;
	}
}
