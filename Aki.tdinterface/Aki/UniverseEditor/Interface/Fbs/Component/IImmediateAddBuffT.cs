namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IImmediateAddBuffT
{
	public EBuffProducerMode Type { get; set; }

	public IImmediateAddBuffT()
	{
		Type = EBuffProducerMode.Immediate;
	}
}
