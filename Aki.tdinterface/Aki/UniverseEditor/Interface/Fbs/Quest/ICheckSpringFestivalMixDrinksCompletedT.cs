namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckSpringFestivalMixDrinksCompletedT
{
	public ESpringFestivalGameplayType Type { get; set; }

	public int Id { get; set; }

	public byte NullMask { get; set; }

	public ICheckSpringFestivalMixDrinksCompletedT()
	{
		Type = ESpringFestivalGameplayType.MixDrinks;
		Id = 0;
		NullMask = 0;
	}
}
