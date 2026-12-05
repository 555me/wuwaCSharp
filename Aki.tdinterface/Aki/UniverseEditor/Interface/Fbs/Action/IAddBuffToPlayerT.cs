using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddBuffToPlayerT
{
	public List<long> BuffIds { get; set; }

	public List<long> PersistOnDestroyBuffIds { get; set; }

	public byte NullMask { get; set; }

	public IAddBuffToPlayerT()
	{
		BuffIds = null;
		PersistOnDestroyBuffIds = null;
		NullMask = 0;
	}
}
