public class FightPhotoConditionData
{
	public string Text;

	public EFightPhotoConditionType ConditionType;

	public FightPhotoConditionData(string text, EFightPhotoConditionType conditionType)
	{
		Text = text;
		ConditionType = conditionType;
	}
}
