namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrActivityInfrastructureStageT
{
	public EInfrActivityBuildStageType Type { get; set; }

	public int Stage { get; set; }

	public IInfrActivityInfrastructureStageT()
	{
		Type = EInfrActivityBuildStageType.Infrastructure;
		Stage = 0;
	}
}
