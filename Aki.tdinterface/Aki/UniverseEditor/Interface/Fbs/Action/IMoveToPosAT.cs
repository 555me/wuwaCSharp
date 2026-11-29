namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveToPosAT
{
	public float Timeout { get; set; }

	public IPosAT Pos { get; set; }

	public IMoveToPosAT()
	{
		Timeout = 0f;
		Pos = null;
	}
}
