using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISequenceUnlockPoints_SetValue
{
	public EInteractUnlockType Type;

	public List<ISequenceInteractStage> Stages;
}
