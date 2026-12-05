namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TCsvTetrisBoardDataT
{
	public int Id { get; set; }

	public ITetrisBoardT Data { get; set; }

	public TCsvTetrisBoardDataT()
	{
		Id = 0;
		Data = null;
	}
}
