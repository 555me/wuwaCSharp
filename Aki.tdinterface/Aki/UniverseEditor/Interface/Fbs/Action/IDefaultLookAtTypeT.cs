namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDefaultLookAtTypeT
{
	public EDefaultLookAtType Type { get; set; }

	public IDefaultLookAtTypeT()
	{
		Type = EDefaultLookAtType.LookAtBubbleEntity;
	}
}
