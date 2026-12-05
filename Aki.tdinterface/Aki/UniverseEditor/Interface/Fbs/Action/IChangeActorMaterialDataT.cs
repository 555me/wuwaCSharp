using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeActorMaterialDataT
{
	public EModifyActorMaterialType Type { get; set; }

	public string MaterialData { get; set; }

	public List<IActorRefT> ActorRefs { get; set; }

	public IChangeActorMaterialDataT()
	{
		Type = EModifyActorMaterialType.ChangeMaterialData;
		MaterialData = null;
		ActorRefs = null;
	}
}
