namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISwitchSeasonT
{
	public EClientSetSeasonStateType Type { get; set; }

	public ESeason Season { get; set; }

	public float TransitionSpeed { get; set; }

	public ISwitchSeasonT()
	{
		Type = EClientSetSeasonStateType.SwitchSeason;
		Season = ESeason.Spring;
		TransitionSpeed = 0f;
	}
}
