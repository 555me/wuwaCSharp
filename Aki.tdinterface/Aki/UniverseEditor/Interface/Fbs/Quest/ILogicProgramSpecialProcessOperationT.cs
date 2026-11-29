namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ILogicProgramSpecialProcessOperationT
{
	public ELogicProgramSpecialProcess Type { get; set; }

	public ILogicProgramSpecialProcessOperationT()
	{
		Type = ELogicProgramSpecialProcess.DisableURO;
	}
}
