namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteTypeT
{
	public EActorFxEmoteType Type { get; set; }

	public IActorFxEmoteTypeT()
	{
		Type = EActorFxEmoteType.Play;
	}
}
