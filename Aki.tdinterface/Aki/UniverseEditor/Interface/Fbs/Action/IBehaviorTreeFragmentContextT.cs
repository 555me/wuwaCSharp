namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBehaviorTreeFragmentContextT
{
	public EVarContext Type { get; set; }

	public int Id { get; set; }

	public IBehaviorTreeFragmentContextT()
	{
		Type = EVarContext.None;
		Id = 0;
	}
}
