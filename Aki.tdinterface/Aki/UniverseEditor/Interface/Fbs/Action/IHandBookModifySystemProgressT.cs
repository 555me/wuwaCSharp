namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandBookModifySystemProgressT
{
	public THandBookProgressOptionUnion Operation { get; set; }

	public IHandBookModifySystemProgressT()
	{
		Operation = null;
	}
}
