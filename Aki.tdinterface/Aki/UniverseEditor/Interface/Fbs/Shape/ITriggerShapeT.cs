namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ITriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public ITriggerShapeT()
	{
		Type = ETriggerShape.Box;
	}
}
