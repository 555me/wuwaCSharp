namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterStandByConfigT
{
	public string Tag { get; set; }

	public float Duration { get; set; }

	public int RepeatTimes { get; set; }

	public int EmotionId { get; set; }

	public byte NullMask { get; set; }

	public IMonsterStandByConfigT()
	{
		Tag = null;
		Duration = 0f;
		RepeatTimes = 0;
		EmotionId = 0;
		NullMask = 0;
	}
}
