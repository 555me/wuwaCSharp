namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddTrialFollowShooterT
{
	public int Id { get; set; }

	public IActiveRangeT ActiveRange { get; set; }

	public IAddTrialFollowShooterT()
	{
		Id = 0;
		ActiveRange = null;
	}
}
