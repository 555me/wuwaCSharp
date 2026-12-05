namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerInputT
{
	public EPlayerInputType Input { get; set; }

	public IPlayerInputT()
	{
		Input = EPlayerInputType.None;
	}
}
