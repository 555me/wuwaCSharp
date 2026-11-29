using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFightMusicsSwitchByTagListT
{
	public EFightMusicsSwitchType Type { get; set; }

	public List<IFightMusicSwitchByTagT> Element { get; set; }

	public IFightMusicsSwitchByTagListT()
	{
		Type = EFightMusicsSwitchType.SwitchByTag;
		Element = null;
	}
}
