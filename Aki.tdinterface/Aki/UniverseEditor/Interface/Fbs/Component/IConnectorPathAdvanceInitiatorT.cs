using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPathAdvanceInitiatorT
{
	public string ActiveState { get; set; }

	public List<int> Paths { get; set; }

	public int TargetEntity { get; set; }

	public float AdvanceSpeed { get; set; }

	public EConnectorPathAdvanceVisualType VisualType { get; set; }

	public IConnectorPathAdvanceVasePlantVisualT VisualConfig { get; set; }

	public List<IDynamicEntityMatchT> KeepConditions { get; set; }

	public byte NullMask { get; set; }

	public IConnectorPathAdvanceInitiatorT()
	{
		ActiveState = null;
		Paths = null;
		TargetEntity = 0;
		AdvanceSpeed = 0f;
		VisualType = EConnectorPathAdvanceVisualType.VasePlant;
		VisualConfig = null;
		KeepConditions = null;
		NullMask = 0;
	}
}
