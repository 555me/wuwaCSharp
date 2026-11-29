namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPlayerIsInDeadEyeProcessT
{
	public ECondition Type { get; set; }

	public bool IsInDeadEyeProcess { get; set; }

	public ICheckPlayerIsInDeadEyeProcessT()
	{
		Type = ECondition.CompareVar;
		IsInDeadEyeProcess = false;
	}
}
