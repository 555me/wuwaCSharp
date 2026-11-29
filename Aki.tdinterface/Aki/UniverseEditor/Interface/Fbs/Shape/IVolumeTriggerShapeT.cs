namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IVolumeTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public string VolumeKey { get; set; }

	public IVolumeTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		VolumeKey = null;
	}
}
