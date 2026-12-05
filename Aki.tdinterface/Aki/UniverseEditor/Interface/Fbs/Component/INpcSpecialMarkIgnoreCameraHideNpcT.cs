namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcSpecialMarkIgnoreCameraHideNpcT
{
	public ESpecialNpcMarkType Type { get; set; }

	public INpcSpecialMarkIgnoreCameraHideNpcT()
	{
		Type = ESpecialNpcMarkType.TrafficLight;
	}
}
