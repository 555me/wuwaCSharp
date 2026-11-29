namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingWaitConfigT
{
	public float MinWaitStreamDuration { get; set; }

	public float MaxWaitStreamDuration { get; set; }

	public IStreamingWaitConfigT()
	{
		MinWaitStreamDuration = 0f;
		MaxWaitStreamDuration = 0f;
	}
}
