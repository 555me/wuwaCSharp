namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWellStreamingRenderSelfConfigT
{
	public string RtActorRefKey { get; set; }

	public string FallbackCubeMapKey { get; set; }

	public IWellStreamingRenderSelfConfigT()
	{
		RtActorRefKey = null;
		FallbackCubeMapKey = null;
	}
}
