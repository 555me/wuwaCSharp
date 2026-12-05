namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcGroupSequencePlaySettingT
{
	public string Mark { get; set; }

	public bool IsLoop { get; set; }

	public bool IsWaitCurrentSequenceFinish { get; set; }

	public INpcGroupSequencePlaySettingT()
	{
		Mark = null;
		IsLoop = false;
		IsWaitCurrentSequenceFinish = false;
	}
}
