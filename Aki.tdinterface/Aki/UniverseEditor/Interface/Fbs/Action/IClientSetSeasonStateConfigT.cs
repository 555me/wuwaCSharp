namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetSeasonStateConfigT
{
	public EClientSetSeasonStateType Type { get; set; }

	public IClientSetSeasonStateConfigT()
	{
		Type = EClientSetSeasonStateType.SwitchSeason;
	}
}
