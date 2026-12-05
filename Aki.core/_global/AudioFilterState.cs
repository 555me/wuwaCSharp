public class AudioFilterState : IFilterState
{
	public int Priority;

	public int Uid;

	public string State { get; set; } = "none";

	public AudioFilterState(int uid, string state, int? priority = null)
	{
		Uid = uid;
		State = state;
		Priority = priority.GetValueOrDefault();
	}

	public static int Compare(AudioFilterState a, AudioFilterState b)
	{
		int num = b.Priority - a.Priority;
		if (num != 0)
		{
			return num;
		}
		return b.Uid - a.Uid;
	}
}
