namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILoopSeasonChangeT
{
	public EClientSetSeasonStateType Type { get; set; }

	public bool EnableLoop { get; set; }

	public ISeasonLoopConfigT SpringConfig { get; set; }

	public ISeasonLoopConfigT SummerConfig { get; set; }

	public ISeasonLoopConfigT AutumnConfig { get; set; }

	public ISeasonLoopConfigT WinterConfig { get; set; }

	public ILoopSeasonChangeT()
	{
		Type = EClientSetSeasonStateType.SwitchSeason;
		EnableLoop = false;
		SpringConfig = null;
		SummerConfig = null;
		AutumnConfig = null;
		WinterConfig = null;
	}
}
