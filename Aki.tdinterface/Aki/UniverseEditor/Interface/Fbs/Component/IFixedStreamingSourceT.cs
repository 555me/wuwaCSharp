namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedStreamingSourceT
{
	public EStreamingSourceMode Type { get; set; }

	public IStreamingSourceConfigT StreamingSourceConfig { get; set; }

	public IFixedStreamingSourceT()
	{
		Type = EStreamingSourceMode.Fixed;
		StreamingSourceConfig = null;
	}
}
