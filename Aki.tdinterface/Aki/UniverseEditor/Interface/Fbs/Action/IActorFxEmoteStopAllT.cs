namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteStopAllT
{
	public EActorFxEmoteStopSubType Type { get; set; }

	public IActorFxEmoteStopAllT()
	{
		Type = EActorFxEmoteStopSubType.StopAll;
	}
}
