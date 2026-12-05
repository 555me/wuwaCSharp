namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITowardEntityConfigT
{
	public string ReferenceActorKey { get; set; }

	public int TargetEntityId { get; set; }

	public ITowardEntityConfigT()
	{
		ReferenceActorKey = null;
		TargetEntityId = 0;
	}
}
