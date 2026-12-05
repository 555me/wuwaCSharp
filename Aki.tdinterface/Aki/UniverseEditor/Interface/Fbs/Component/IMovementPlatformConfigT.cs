using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMovementPlatformConfigT
{
	public List<int> PlayerAttachTags { get; set; }

	public int SafePointId { get; set; }

	public byte NullMask { get; set; }

	public IMovementPlatformConfigT()
	{
		PlayerAttachTags = null;
		SafePointId = 0;
		NullMask = 0;
	}
}
