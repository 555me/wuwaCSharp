namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeActorTalkerT
{
	public int ActorIndex { get; set; }

	public int Talker { get; set; }

	public IChangeActorTalkerT()
	{
		ActorIndex = 0;
		Talker = 0;
	}
}
