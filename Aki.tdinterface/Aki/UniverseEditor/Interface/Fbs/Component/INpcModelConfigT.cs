namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcModelConfigT
{
	public ENpcModelType Type { get; set; }

	public INpcModelConfigT()
	{
		Type = ENpcModelType.Mesh;
	}
}
