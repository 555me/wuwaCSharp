namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleCtrlTriggerConfigT
{
	public ETeleCtrlTriggerType Type { get; set; }

	public ITeleCtrlTriggerConfigT()
	{
		Type = ETeleCtrlTriggerType.MechascoutJavelin;
	}
}
