namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMeshNpcModelT
{
	public ENpcModelType Type { get; set; }

	public string Mesh { get; set; }

	public IMeshNpcModelT()
	{
		Type = ENpcModelType.Mesh;
		Mesh = null;
	}
}
