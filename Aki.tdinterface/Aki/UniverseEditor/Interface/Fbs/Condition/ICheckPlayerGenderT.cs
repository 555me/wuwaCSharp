namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerGenderT
{
	public ECondition Type { get; set; }

	public EGender Gender { get; set; }

	public ICheckPlayerGenderT()
	{
		Type = ECondition.CompareVar;
		Gender = EGender.M;
	}
}
