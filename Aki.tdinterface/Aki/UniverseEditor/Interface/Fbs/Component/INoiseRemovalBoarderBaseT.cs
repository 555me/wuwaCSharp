namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalBoarderBaseT
{
	public ENoiseRemovalBoarderShape Type { get; set; }

	public INoiseRemovalBoarderBaseT()
	{
		Type = ENoiseRemovalBoarderShape.Box;
	}
}
