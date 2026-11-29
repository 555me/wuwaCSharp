using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class LevelSequenceFrameEventComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<ILevelSequenceSectionInfo> ForwardSections;

	public List<ILevelSequenceSectionInfo> BackWardSections;
}
