public class EventModelInfo : IAudioInfo
{
	public string Event = "";

	public bool Start { get; set; }

	public EventModelInfo(string @event)
	{
		Event = @event;
		Start = false;
	}

	public string? GetName()
	{
		return Event;
	}

	public string? GetAudioEvent()
	{
		return Event;
	}

	public bool IsValid()
	{
		return Event != "";
	}

	public bool IsAudioEventValid()
	{
		return Event != "";
	}

	public object GetCompare()
	{
		return Event;
	}
}
