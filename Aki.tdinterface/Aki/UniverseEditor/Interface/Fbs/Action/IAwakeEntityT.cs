using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAwakeEntityT
{
	public IAwakeWithTransformVarT Position { get; set; }

	public bool IsSnap { get; set; }

	public List<int> EntityIds { get; set; }

	public byte NullMask { get; set; }

	public IAwakeEntityT()
	{
		Position = null;
		IsSnap = false;
		EntityIds = null;
		NullMask = 0;
	}
}
