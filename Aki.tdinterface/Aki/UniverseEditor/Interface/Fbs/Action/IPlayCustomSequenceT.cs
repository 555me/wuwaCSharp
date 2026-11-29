using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayCustomSequenceT
{
	public int CustomSeqId { get; set; }

	public List<int> WhoIds { get; set; }

	public bool ResetCamera { get; set; }

	public byte NullMask { get; set; }

	public IPlayCustomSequenceT()
	{
		CustomSeqId = 0;
		WhoIds = null;
		ResetCamera = false;
		NullMask = 0;
	}
}
