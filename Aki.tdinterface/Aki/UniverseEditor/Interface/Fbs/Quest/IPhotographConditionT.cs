using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographConditionT
{
	public string TidTip { get; set; }

	public TPhotographTargetUnion Target { get; set; }

	public List<TPhotographSubTargetUnion> SubTargets { get; set; }

	public byte NullMask { get; set; }

	public IPhotographConditionT()
	{
		TidTip = null;
		Target = null;
		SubTargets = null;
		NullMask = 0;
	}
}
