namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWellStreamingRenderConfigT
{
	public IWellStreamingRenderSelfConfigT SelfConfig { get; set; }

	public IWellStreamingRenderPointConfigT AsStreamPointConfig { get; set; }

	public IWellStreamingRenderConfigT()
	{
		SelfConfig = null;
		AsStreamPointConfig = null;
	}
}
