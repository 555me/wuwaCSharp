namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlaySpineAnimationT
{
	public ESetSpineAnimation Type { get; set; }

	public string Name { get; set; }

	public bool IsLoop { get; set; }

	public IPlaySpineAnimationT()
	{
		Type = ESetSpineAnimation.Play;
		Name = null;
		IsLoop = false;
	}
}
