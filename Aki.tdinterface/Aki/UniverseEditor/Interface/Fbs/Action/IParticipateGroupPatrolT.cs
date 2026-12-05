namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IParticipateGroupPatrolT
{
	public ELeisureInteract Type { get; set; }

	public int GroupAiEntityId { get; set; }

	public IParticipateGroupPatrolT()
	{
		Type = ELeisureInteract.CustomSkill;
		GroupAiEntityId = 0;
	}
}
