namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAddBuffModeT
{
	public EBuffProducerMode Type { get; set; }

	public IAddBuffModeT()
	{
		Type = EBuffProducerMode.Immediate;
	}
}
