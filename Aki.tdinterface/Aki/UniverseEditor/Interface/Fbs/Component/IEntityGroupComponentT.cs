using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGroupComponentT
{
	public bool Disabled { get; set; }

	public List<int> EntityIds { get; set; }

	public List<IEntityStateTriggerT> StateTriggers { get; set; }

	public IFinishStateTriggerT FinishState { get; set; }

	public IFailureStateTriggerT FailureState { get; set; }

	public byte NullMask { get; set; }

	public IEntityGroupComponentT()
	{
		Disabled = false;
		EntityIds = null;
		StateTriggers = null;
		FinishState = null;
		FailureState = null;
		NullMask = 0;
	}
}
