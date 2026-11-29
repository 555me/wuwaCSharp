namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckInfrastructureStageT
{
	public ECheckSystemStateType Type { get; set; }

	public EInfrastructureStage InfrastructureStage { get; set; }

	public ICheckInfrastructureStageT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		InfrastructureStage = EInfrastructureStage.None;
	}
}
