using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IConnectorPathAdvanceInitiator_SetValue
{
	public string ActiveState;

	public List<int> Paths;

	public int TargetEntity;

	public float AdvanceSpeed;

	public EConnectorPathAdvanceVisualType VisualType;

	public IConnectorPathAdvanceVasePlantVisual? VisualConfig;

	public List<IDynamicEntityMatch>? KeepConditions;
}
