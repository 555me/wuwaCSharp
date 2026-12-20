using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ChangePhantomFormation_SetValue
{
	public int FormationId;

	public bool? RetainRole;

	public int? TeleportEntityId;

	public int? TeleportRuntimeEntityId;

	public List<long>? AppendBuffIds;
}
