namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingSourceTriggerPointComponentT
{
	public bool Disabled { get; set; }

	public int Radius { get; set; }

	public TStreamingSourceConfigUnion StreamingSource { get; set; }

	public byte NullMask { get; set; }

	public IStreamingSourceTriggerPointComponentT()
	{
		Disabled = false;
		Radius = 0;
		StreamingSource = null;
		NullMask = 0;
	}
}
