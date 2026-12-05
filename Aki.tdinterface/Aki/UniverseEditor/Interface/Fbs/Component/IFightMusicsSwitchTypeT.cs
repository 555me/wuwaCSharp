namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFightMusicsSwitchTypeT
{
	public EFightMusicsSwitchType Type { get; set; }

	public IFightMusicsSwitchTypeT()
	{
		Type = EFightMusicsSwitchType.SwitchByTag;
	}
}
