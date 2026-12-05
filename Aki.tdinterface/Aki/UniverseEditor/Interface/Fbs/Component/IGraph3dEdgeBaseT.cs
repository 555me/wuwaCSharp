namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dEdgeBaseT
{
	public int Id { get; set; }

	public int From { get; set; }

	public int To { get; set; }

	public IGraph3dEdgeBaseT()
	{
		Id = 0;
		From = 0;
		To = 0;
	}
}
