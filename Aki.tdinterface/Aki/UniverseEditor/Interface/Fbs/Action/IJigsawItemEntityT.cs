using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IJigsawItemEntityT
{
	public EResetEntityType Type { get; set; }

	public List<int> EntityIds { get; set; }

	public IJigsawItemEntityT()
	{
		Type = EResetEntityType.TeleControl;
		EntityIds = null;
	}
}
