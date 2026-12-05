namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreGenderCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public EGender Gender { get; set; }

	public IPreGenderCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		Gender = EGender.M;
	}
}
