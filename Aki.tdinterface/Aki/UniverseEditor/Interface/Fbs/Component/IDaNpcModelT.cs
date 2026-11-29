namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDaNpcModelT
{
	public ENpcModelType Type { get; set; }

	public string Da { get; set; }

	public IDaNpcModelT()
	{
		Type = ENpcModelType.Mesh;
		Da = null;
	}
}
