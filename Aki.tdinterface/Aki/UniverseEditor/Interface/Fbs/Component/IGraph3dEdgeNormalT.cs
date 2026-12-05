namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGraph3dEdgeNormalT
{
	public int Id { get; set; }

	public int From { get; set; }

	public int To { get; set; }

	public IGraph3dEdgeNormalT()
	{
		Id = 0;
		From = 0;
		To = 0;
	}
}
