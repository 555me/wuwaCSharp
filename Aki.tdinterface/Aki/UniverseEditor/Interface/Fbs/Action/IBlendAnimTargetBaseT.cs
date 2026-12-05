namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBlendAnimTargetBaseT
{
	public EBlendAnimTarget Type { get; set; }

	public IBlendAnimTargetBaseT()
	{
		Type = EBlendAnimTarget.Player;
	}
}
