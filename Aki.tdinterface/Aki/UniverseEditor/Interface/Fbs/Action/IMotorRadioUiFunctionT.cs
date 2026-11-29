namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorRadioUiFunctionT
{
	public EEnableFunctionType Type { get; set; }

	public TMotorRadioOperationRestrictionUnion DisplayMode { get; set; }

	public IMotorRadioUiFunctionT()
	{
		Type = EEnableFunctionType.TeleportDungeon;
		DisplayMode = null;
	}
}
