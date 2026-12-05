namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPrefabCompTransformT
{
	public string ReferenceActorKey { get; set; }

	public IPrefabCompTransformItemT Location { get; set; }

	public IPrefabCompTransformItemT Rotation { get; set; }

	public IPrefabCompTransformItemT Scale { get; set; }

	public IPrefabCompTransformT()
	{
		ReferenceActorKey = null;
		Location = null;
		Rotation = null;
		Scale = null;
	}
}
