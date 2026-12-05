namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddFlowInteractOptionT
{
	public IInteractOptionT Option { get; set; }

	public int EntityId { get; set; }

	public bool DelayRemoveByQuestEnd { get; set; }

	public string InteractToken { get; set; }

	public byte NullMask { get; set; }

	public IAddFlowInteractOptionT()
	{
		Option = null;
		EntityId = 0;
		DelayRemoveByQuestEnd = false;
		InteractToken = null;
		NullMask = 0;
	}
}
