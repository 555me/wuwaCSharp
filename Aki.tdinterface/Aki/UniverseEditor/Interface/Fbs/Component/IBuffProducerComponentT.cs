namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBuffProducerComponentT
{
	public bool Disabled { get; set; }

	public TAddBuffModeUnion AddBuffMode { get; set; }

	public long BuffId { get; set; }

	public byte NullMask { get; set; }

	public IBuffProducerComponentT()
	{
		Disabled = false;
		AddBuffMode = null;
		BuffId = 0L;
		NullMask = 0;
	}
}
