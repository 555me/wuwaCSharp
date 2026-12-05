namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INewSplineMoveTypeT
{
	public ENewSplineMoveType Type { get; set; }

	public INewSplineMoveTypeT()
	{
		Type = ENewSplineMoveType.FrontAxleTracking;
	}
}
