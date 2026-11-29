namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtContextT
{
	public EVarContext Type { get; set; }

	public int Id { get; set; }

	public ICommonBtContextT()
	{
		Type = EVarContext.None;
		Id = 0;
	}
}
