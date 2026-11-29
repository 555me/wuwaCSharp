using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISequenceUnlockPointsT
{
	public EInteractUnlockType Type { get; set; }

	public List<ISequenceInteractStageT> Stages { get; set; }

	public ISequenceUnlockPointsT()
	{
		Type = EInteractUnlockType.Sequence;
		Stages = null;
	}
}
