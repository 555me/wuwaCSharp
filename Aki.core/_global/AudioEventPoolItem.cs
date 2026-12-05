using UnrealEngine;

public class AudioEventPoolItem
{
	public UAkAudioEvent? AudioEvent;

	public double LastActiveTime;

	public AudioEventPoolItem(UAkAudioEvent @event, long? time = null)
	{
		AudioEvent = @event;
		LastActiveTime = ((double?)time) ?? Time.Instance.Now;
	}

	public void UpdateEvent(UAkAudioEvent? @event)
	{
		if (@event != null)
		{
			AudioEvent = @event;
		}
		LastActiveTime = Time.Instance.Now;
	}

	public void Destroy()
	{
		if (AudioEvent != null)
		{
			AudioEvent = null;
		}
	}
}
