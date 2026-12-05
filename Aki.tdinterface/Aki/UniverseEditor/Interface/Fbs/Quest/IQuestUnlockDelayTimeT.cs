namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IQuestUnlockDelayTimeT
{
	public int Day { get; set; }

	public int Hour { get; set; }

	public int Minute { get; set; }

	public IQuestUnlockDelayTimeT()
	{
		Day = 0;
		Hour = 0;
		Minute = 0;
	}
}
