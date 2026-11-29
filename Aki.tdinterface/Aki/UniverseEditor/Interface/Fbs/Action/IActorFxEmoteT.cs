namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteT
{
	public int ActorIndex { get; set; }

	public TActorFxEmoteUnion FxEmote { get; set; }

	public IActorFxEmoteT()
	{
		ActorIndex = 0;
		FxEmote = null;
	}
}
