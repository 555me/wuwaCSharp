namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerBlendAnimTargetT
{
	public EBlendAnimTarget Type { get; set; }

	public IPlayerBlendAnimTargetT()
	{
		Type = EBlendAnimTarget.Player;
	}
}
