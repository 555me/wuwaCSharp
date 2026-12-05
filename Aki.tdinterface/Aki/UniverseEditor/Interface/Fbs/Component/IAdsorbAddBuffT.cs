namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAdsorbAddBuffT
{
	public EBuffProducerMode Type { get; set; }

	public int Speed { get; set; }

	public IAdsorbAddBuffT()
	{
		Type = EBuffProducerMode.Immediate;
		Speed = 0;
	}
}
