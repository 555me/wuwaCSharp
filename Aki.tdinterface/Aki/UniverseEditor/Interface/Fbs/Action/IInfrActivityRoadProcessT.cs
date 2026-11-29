namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrActivityRoadProcessT
{
	public EInfrActivityBuildStageType Type { get; set; }

	public int Id { get; set; }

	public IInfrActivityRoadProcessT()
	{
		Type = EInfrActivityBuildStageType.Infrastructure;
		Id = 0;
	}
}
