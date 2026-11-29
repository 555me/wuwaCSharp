namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingSourceConfigBaseT
{
	public EStreamingSourceMode Type { get; set; }

	public IStreamingSourceConfigBaseT()
	{
		Type = EStreamingSourceMode.Fixed;
	}
}
