using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILevelPlayInformationViewT
{
	public EInformationViewType Type { get; set; }

	public List<ILevelPlayInformationT> InformationConfig { get; set; }

	public ILevelPlayInformationViewT()
	{
		Type = EInformationViewType.LevelPlay;
		InformationConfig = null;
	}
}
