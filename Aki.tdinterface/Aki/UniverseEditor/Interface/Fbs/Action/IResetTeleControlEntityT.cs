using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetTeleControlEntityT
{
	public EResetEntityType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IResetTeleControlEntityT()
	{
		Type = EResetEntityType.TeleControl;
		EntityIds = null;
	}
}
