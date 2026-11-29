namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPlayerOperationRestrictionT
{
	public EPlayerOperationType Type { get; set; }

	public ISetPlayerOperationRestrictionT()
	{
		Type = EPlayerOperationType.EnableAll;
	}
}
