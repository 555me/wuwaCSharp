using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IChangeEntityStateBatchDirectly_SetValue
{
	public EChangeEntityState Type;

	public int EntityId;

	public List<int> EntityIds;

	public string State;

	public bool? DelayChange;
}
