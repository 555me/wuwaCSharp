namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrActivityBuildStageOptionT
{
	public EInfrActivityBuildStageType Type { get; set; }

	public IInfrActivityBuildStageOptionT()
	{
		Type = EInfrActivityBuildStageType.Infrastructure;
	}
}
