namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetAreaStateT
{
	public int AreaId { get; set; }

	public int State { get; set; }

	public ISetAreaStateT()
	{
		AreaId = 0;
		State = 0;
	}
}
