namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMeshAnimalModelT
{
	public EAnimalModelType Type { get; set; }

	public string Mesh { get; set; }

	public IMeshAnimalModelT()
	{
		Type = EAnimalModelType.Mesh;
		Mesh = null;
	}
}
