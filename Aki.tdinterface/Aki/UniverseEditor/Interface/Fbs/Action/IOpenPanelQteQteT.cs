namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenPanelQteQteT
{
	public EOpenQteType Type { get; set; }

	public int Id { get; set; }

	public IOpenPanelQteQteT()
	{
		Type = EOpenQteType.PanelQte;
		Id = 0;
	}
}
