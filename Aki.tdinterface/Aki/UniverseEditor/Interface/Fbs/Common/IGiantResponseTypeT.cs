namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantResponseTypeT
{
	public EGiantResponseType Type { get; set; }

	public IGiantResponseTypeT()
	{
		Type = EGiantResponseType.PlayAnimation;
	}
}
