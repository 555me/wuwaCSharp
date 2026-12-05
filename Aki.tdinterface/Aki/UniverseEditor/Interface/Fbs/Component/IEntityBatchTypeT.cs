namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityBatchTypeT
{
	public EEntityBatchType Type { get; set; }

	public IEntityBatchTypeT()
	{
		Type = EEntityBatchType.EntityList;
	}
}
