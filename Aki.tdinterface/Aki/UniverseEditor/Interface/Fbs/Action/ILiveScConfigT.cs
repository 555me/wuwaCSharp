namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveScConfigT
{
	public int ScId { get; set; }

	public float DelayTime { get; set; }

	public ILiveScConfigT()
	{
		ScId = 0;
		DelayTime = 0f;
	}
}
