using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAfterTeleportConfigT
{
	public IVectorInfoT Direction { get; set; }

	public List<int> BuffEffectIds { get; set; }

	public IVectorInfoT TeleportToSelfPos { get; set; }

	public int RailEntityId { get; set; }

	public string SlidePerformDaPath { get; set; }

	public byte NullMask { get; set; }

	public IAfterTeleportConfigT()
	{
		Direction = null;
		BuffEffectIds = null;
		TeleportToSelfPos = null;
		RailEntityId = 0;
		SlidePerformDaPath = null;
		NullMask = 0;
	}
}
