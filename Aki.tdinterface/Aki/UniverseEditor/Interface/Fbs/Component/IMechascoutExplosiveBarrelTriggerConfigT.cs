namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMechascoutExplosiveBarrelTriggerConfigT
{
	public ETeleCtrlTriggerType Type { get; set; }

	public IMechascoutExplosiveBarrelTriggerConfigT()
	{
		Type = ETeleCtrlTriggerType.MechascoutJavelin;
	}
}
