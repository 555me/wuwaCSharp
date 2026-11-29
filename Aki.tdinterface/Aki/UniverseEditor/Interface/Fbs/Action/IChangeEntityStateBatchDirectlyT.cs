using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeEntityStateBatchDirectlyT
{
	public EChangeEntityState Type { get; set; }

	public int EntityId { get; set; }

	public List<int> EntityIds { get; set; }

	public string State { get; set; }

	public bool DelayChange { get; set; }

	public byte NullMask { get; set; }

	public IChangeEntityStateBatchDirectlyT()
	{
		Type = EChangeEntityState.Directly;
		EntityId = 0;
		EntityIds = null;
		State = null;
		DelayChange = false;
		NullMask = 0;
	}
}
