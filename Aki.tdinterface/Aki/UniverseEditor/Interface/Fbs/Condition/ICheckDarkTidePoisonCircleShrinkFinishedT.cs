namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDarkTidePoisonCircleShrinkFinishedT
{
	public ECondition Type { get; set; }

	public int Level { get; set; }

	public ICheckDarkTidePoisonCircleShrinkFinishedT()
	{
		Type = ECondition.CompareVar;
		Level = 0;
	}
}
