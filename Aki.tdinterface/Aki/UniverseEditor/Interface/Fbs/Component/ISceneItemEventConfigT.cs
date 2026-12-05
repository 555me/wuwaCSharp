using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemEventConfigT
{
	public string EntityStateTagName { get; set; }

	public List<ISceneItemSequenceEventDataT> SequenceEvents { get; set; }

	public byte NullMask { get; set; }

	public ISceneItemEventConfigT()
	{
		EntityStateTagName = null;
		SequenceEvents = null;
		NullMask = 0;
	}
}
