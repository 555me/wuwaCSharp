using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangePhantomFormationT
{
	public int FormationId { get; set; }

	public bool RetainRole { get; set; }

	public int TeleportEntityId { get; set; }

	public List<long> AppendBuffIds { get; set; }

	public byte NullMask { get; set; }

	public IChangePhantomFormationT()
	{
		FormationId = 0;
		RetainRole = false;
		TeleportEntityId = 0;
		AppendBuffIds = null;
		NullMask = 0;
	}
}
