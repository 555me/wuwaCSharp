namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IActorRefVolumeT
{
	public ETriggerShape Type { get; set; }

	public IActorRefVolumeT()
	{
		Type = ETriggerShape.Box;
	}
}
