namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantResponsePlayAnimationT
{
	public EGiantResponseType Type { get; set; }

	public int GiantAnimationId { get; set; }

	public IGiantResponsePlayAnimationT()
	{
		Type = EGiantResponseType.PlayAnimation;
		GiantAnimationId = 0;
	}
}
