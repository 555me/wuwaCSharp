namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendAiEventT
{
	public int EntityId { get; set; }

	public EAiEventType EventType { get; set; }

	public byte NullMask { get; set; }

	public ISendAiEventT()
	{
		EntityId = 0;
		EventType = EAiEventType.CatAndDogPlayFlow;
		NullMask = 0;
	}
}
