namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStateProgramSpecialProcessBaseT
{
	public ELogicProgramSpecialProcess Type { get; set; }

	public IStateProgramSpecialProcessBaseT()
	{
		Type = ELogicProgramSpecialProcess.ChangeTeamOptimization;
	}
}
