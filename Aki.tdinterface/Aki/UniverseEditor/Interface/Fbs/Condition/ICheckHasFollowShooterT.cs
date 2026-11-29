namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHasFollowShooterT
{
	public ECondition Type { get; set; }

	public bool Has { get; set; }

	public int Id { get; set; }

	public ICheckHasFollowShooterT()
	{
		Type = ECondition.CompareVar;
		Has = false;
		Id = 0;
	}
}
