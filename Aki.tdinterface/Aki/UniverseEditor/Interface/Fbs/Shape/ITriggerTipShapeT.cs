namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITriggerTipShapeT
{
	public ETriggerTipShape Type { get; set; }

	public ITriggerTipShapeT()
	{
		Type = ETriggerTipShape.Box;
	}
}
