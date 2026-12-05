namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INoiseRemovalSphereBoarderT
{
	public ENoiseRemovalBoarderShape Type { get; set; }

	public float Radius { get; set; }

	public INoiseRemovalSphereBoarderT()
	{
		Type = ENoiseRemovalBoarderShape.Box;
		Radius = 0f;
	}
}
