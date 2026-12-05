namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorFxEmoteStopSubTypeT
{
	public EActorFxEmoteStopSubType Type { get; set; }

	public IActorFxEmoteStopSubTypeT()
	{
		Type = EActorFxEmoteStopSubType.StopAll;
	}
}
