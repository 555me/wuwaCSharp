namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetSpineAnimationTypeT
{
	public ESetSpineAnimation Type { get; set; }

	public ISetSpineAnimationTypeT()
	{
		Type = ESetSpineAnimation.Play;
	}
}
