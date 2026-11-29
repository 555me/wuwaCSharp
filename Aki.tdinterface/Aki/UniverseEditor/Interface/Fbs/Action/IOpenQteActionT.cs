namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenQteActionT
{
	public TOpenQteConfigUnion Config { get; set; }

	public IOpenQteActionT()
	{
		Config = null;
	}
}
