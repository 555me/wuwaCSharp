namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientSetPlayerOperationRestrictionT
{
	public EPlayerOperationType Type { get; set; }

	public IClientSetPlayerOperationRestrictionT()
	{
		Type = EPlayerOperationType.EnableAll;
	}
}
