namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetElementalBoxToTargetT
{
	public int ElementalBoxId { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public ISetElementalBoxToTargetT()
	{
		ElementalBoxId = 0;
		Target = null;
	}
}
