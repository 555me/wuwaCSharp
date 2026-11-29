public class RedDotEventData
{
	public TRedDotCheckEvent Event { get; set; }

	public int Id { get; set; }

	public string RedDotName { get; set; }

	public RedDotEventData(TRedDotCheckEvent @event, int id, string redDotName)
	{
		Event = @event;
		Id = id;
		RedDotName = redDotName;
	}

	public void HandleEvent()
	{
		Event(Id);
	}
}
