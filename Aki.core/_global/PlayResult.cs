using System.Collections.Generic;

public class PlayResult
{
	public string EventPath = "";

	public List<int> PlayingIds = new List<int>();

	public List<int> CallbackIds = new List<int>();

	public void Reset()
	{
		PlayingIds.Clear();
		CallbackIds.Clear();
	}

	public void AddPlayingId(int id)
	{
		if (id != 0 && !PlayingIds.Contains(id))
		{
			PlayingIds.Add(id);
		}
	}

	public void AddCallbackId(int id)
	{
		if (id != 0 && !CallbackIds.Contains(id))
		{
			CallbackIds.Add(id);
		}
	}

	public void RemoveCallbackId(int id)
	{
		int num = CallbackIds.IndexOf(id);
		if (num > -1)
		{
			CallbackIds.RemoveAt(num);
		}
	}
}
