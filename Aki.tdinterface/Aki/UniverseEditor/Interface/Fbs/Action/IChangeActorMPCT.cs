namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeActorMPCT
{
	public EModifyActorMaterialType Type { get; set; }

	public string MpcData { get; set; }

	public IChangeActorMPCT()
	{
		Type = EModifyActorMaterialType.ChangeMaterialData;
		MpcData = null;
	}
}
