namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyMaterialConfigT
{
	public EModifyActorMaterialType Type { get; set; }

	public IModifyMaterialConfigT()
	{
		Type = EModifyActorMaterialType.ChangeMaterialData;
	}
}
