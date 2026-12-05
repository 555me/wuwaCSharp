namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpecialAnimalTypeConfigT
{
	public ESpecialAnimalType Type { get; set; }

	public ISpecialAnimalTypeConfigT()
	{
		Type = ESpecialAnimalType.CollectAnimal;
	}
}
