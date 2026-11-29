namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFollowShooterActiveT
{
	public ECondition Type { get; set; }

	public bool Active { get; set; }

	public int Id { get; set; }

	public ICheckFollowShooterActiveT()
	{
		Type = ECondition.CompareVar;
		Active = false;
		Id = 0;
	}
}
