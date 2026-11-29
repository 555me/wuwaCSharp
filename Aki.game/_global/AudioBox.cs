public class AudioBox
{
	public int Priority;

	public int PbDataId;

	public EAudioBoxType BoxType;

	public static int Compare(AudioBox a, AudioBox b)
	{
		int num = b.Priority - a.Priority;
		if (num == 0)
		{
			num--;
		}
		return num;
	}

	public AudioBox(int priority, int pbDataId, EAudioBoxType boxType)
	{
		Priority = priority;
		PbDataId = pbDataId;
		BoxType = boxType;
	}
}
