namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStateProgramSpecialProcessChangeTeamOptimizationT
{
	public ELogicProgramSpecialProcess Type { get; set; }

	public bool IsOpenBlackScreen { get; set; }

	public byte NullMask { get; set; }

	public IStateProgramSpecialProcessChangeTeamOptimizationT()
	{
		Type = ELogicProgramSpecialProcess.ChangeTeamOptimization;
		IsOpenBlackScreen = false;
		NullMask = 0;
	}
}
