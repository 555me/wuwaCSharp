namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQteConfigT
{
	public EOpenQteType Type { get; set; }

	public IOpenQteConfigT()
	{
		Type = EOpenQteType.PanelQte;
	}
}
