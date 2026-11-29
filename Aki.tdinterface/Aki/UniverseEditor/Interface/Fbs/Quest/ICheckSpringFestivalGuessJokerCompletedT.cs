namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckSpringFestivalGuessJokerCompletedT
{
	public ESpringFestivalGameplayType Type { get; set; }

	public int Id { get; set; }

	public byte NullMask { get; set; }

	public ICheckSpringFestivalGuessJokerCompletedT()
	{
		Type = ESpringFestivalGameplayType.MixDrinks;
		Id = 0;
		NullMask = 0;
	}
}
