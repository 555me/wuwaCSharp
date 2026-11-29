namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnimalModelConfigT
{
	public EAnimalModelType Type { get; set; }

	public IAnimalModelConfigT()
	{
		Type = EAnimalModelType.Mesh;
	}
}
