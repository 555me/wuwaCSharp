using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelSequenceFrameEventComponentT
{
	public bool Disabled { get; set; }

	public List<ILevelSequenceSectionInfoT> ForwardSections { get; set; }

	public List<ILevelSequenceSectionInfoT> BackWardSections { get; set; }

	public byte NullMask { get; set; }

	public ILevelSequenceFrameEventComponentT()
	{
		Disabled = false;
		ForwardSections = null;
		BackWardSections = null;
		NullMask = 0;
	}
}
