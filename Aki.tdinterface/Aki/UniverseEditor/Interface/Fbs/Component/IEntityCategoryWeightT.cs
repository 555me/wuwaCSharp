namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityCategoryWeightT
{
	public IStaticEntitiyMatchT EntitiyMatch { get; set; }

	public int Weight { get; set; }

	public IEntityCategoryWeightT()
	{
		EntitiyMatch = null;
		Weight = 0;
	}
}
